-- NEO LIFE Shop System schema and RPC.
-- Apply to the linked project only after reviewing the target environment.
create table if not exists public.shop_purchase_events (
  id bigint generated always as identity primary key,
  user_id uuid not null references auth.users(id) on delete cascade,
  event_id uuid not null,
  item_id text not null references public.store_catalog(id) on delete restrict,
  currency text not null check (currency in ('coins','gems')),
  amount bigint not null check (amount >= 0),
  created_at timestamptz not null default now(),
  unique(user_id,event_id)
);
alter table public.shop_purchase_events enable row level security;
revoke all on public.shop_purchase_events from anon, authenticated;
grant select,insert on public.shop_purchase_events to service_role;
grant usage,select on sequence public.shop_purchase_events_id_seq to service_role;

create unique index if not exists wallet_transactions_shop_reference_uidx
on public.wallet_transactions(user_id,reference_id)
where reason='shop_purchase' and reference_id is not null;

alter table public.store_catalog drop constraint if exists store_catalog_item_type_check;
alter table public.store_catalog add constraint store_catalog_item_type_check
check (item_type = any (array['outfit','vehicle','pet','furniture','decoration','tool','cosmetic','consumable']::text[]));

create schema if not exists private;
revoke all on schema private from public,anon,authenticated;
grant usage on schema private to service_role;

create or replace function private.purchase_store_item(
  p_user_id uuid,p_item_id text,p_currency text,p_event_id uuid
) returns jsonb
language plpgsql security definer set search_path = ''
as $$
declare
  v_item public.store_catalog%rowtype;
  v_wallet public.player_wallets%rowtype;
  v_owned public.player_inventory%rowtype;
  v_cost bigint;
  v_balance bigint;
  v_event_id bigint;
  v_reference text;
begin
  if p_user_id is null or p_event_id is null or p_item_id is null then
    raise exception 'Missing purchase details';
  end if;
  if p_currency is null or p_currency not in ('coins','gems') then
    raise exception 'Unsupported currency';
  end if;
  select * into v_item from public.store_catalog where id=p_item_id and is_available=true;
  if not found then raise exception 'This shop item is unavailable'; end if;
  v_cost := case when p_currency='coins' then v_item.price_coins else v_item.price_gems end;
  if v_cost = 0 and (v_item.price_coins > 0 or v_item.price_gems > 0) then
    raise exception 'Item is not sold for selected currency';
  end if;
  insert into public.shop_purchase_events(user_id,event_id,item_id,currency,amount)
  values(p_user_id,p_event_id,v_item.id,p_currency,v_cost)
  on conflict(user_id,event_id) do nothing returning id into v_event_id;
  if v_event_id is null then
    return jsonb_build_object('status','already_processed','item_id',v_item.id);
  end if;
  insert into public.player_wallets(user_id,coins,gems) values(p_user_id,0,0)
  on conflict(user_id) do nothing;
  select * into v_wallet from public.player_wallets where user_id=p_user_id for update;
  v_balance := case when p_currency='coins' then v_wallet.coins else v_wallet.gems end;
  if v_balance < v_cost then raise exception 'Not enough %',p_currency; end if;
  select * into v_owned from public.player_inventory
  where user_id=p_user_id and item_id=v_item.id for update;
  if found then
    if not v_item.is_stackable then raise exception 'You already own this item'; end if;
    if v_owned.quantity >= v_item.max_stack then raise exception 'Maximum stack reached'; end if;
    update public.player_inventory set quantity=quantity+1 where id=v_owned.id;
  else
    insert into public.player_inventory(user_id,item_id,quantity,equipped)
    values(p_user_id,v_item.id,1,false);
  end if;
  if p_currency='coins' then
    update public.player_wallets set coins=coins-v_cost,updated_at=now() where user_id=p_user_id;
  else
    update public.player_wallets set gems=gems-v_cost,updated_at=now() where user_id=p_user_id;
  end if;
  if v_cost > 0 then
    v_reference := 'shop:' || v_event_id::text;
    insert into public.wallet_transactions(user_id,currency,amount,reason,reference_id)
    values(p_user_id,p_currency,-v_cost,'shop_purchase',v_reference);
  end if;
  return jsonb_build_object('status','success','item_id',v_item.id,'currency',p_currency,
    'amount',v_cost,'coins',case when p_currency='coins' then v_wallet.coins-v_cost else v_wallet.coins end,
    'gems',case when p_currency='gems' then v_wallet.gems-v_cost else v_wallet.gems end);
end;
$$;
revoke all on function private.purchase_store_item(uuid,text,text,uuid) from public,anon,authenticated;
grant execute on function private.purchase_store_item(uuid,text,text,uuid) to service_role;

create or replace function public.purchase_store_item(
  p_user_id uuid,p_item_id text,p_currency text,p_event_id uuid
) returns jsonb
language sql security invoker set search_path = ''
as $
  select private.purchase_store_item(p_user_id,p_item_id,p_currency,p_event_id);
$;
revoke all on function public.purchase_store_item(uuid,text,text,uuid) from public,anon,authenticated;
grant execute on function public.purchase_store_item(uuid,text,text,uuid) to service_role;
