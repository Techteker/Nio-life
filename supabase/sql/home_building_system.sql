-- NEO LIFE Home Building & Furniture Placement
-- Uses existing public.player_homes, player_inventory, store_catalog and world_regions.

create schema if not exists private;
revoke all on schema private from public, anon, authenticated;
grant usage on schema private to service_role;

create unique index if not exists player_homes_user_region_uidx
on public.player_homes(user_id, region_id)
where region_id is not null;

drop policy if exists "Players manage own homes" on public.player_homes;
drop policy if exists "Players read own homes" on public.player_homes;
create policy "Players read own homes"
on public.player_homes for select to authenticated
using ((select auth.uid()) = user_id);

revoke insert, update, delete, truncate on public.player_homes from anon, authenticated;
grant select on public.player_homes to authenticated;
grant select, insert, update on public.player_homes to service_role;

create or replace function private.save_player_home(
  p_user_id uuid, p_region_id text, p_home_name text, p_layout jsonb
) returns jsonb
language plpgsql
security definer
set search_path = ''
as $$
declare
  v_home public.player_homes%rowtype;
  v_placement jsonb;
  v_item_id text;
  v_x numeric;
  v_y numeric;
  v_z numeric;
  v_rotation numeric;
  v_placement_count integer;
begin
  if p_user_id is null or p_region_id is null or p_layout is null then
    raise exception 'Missing home details';
  end if;
  if jsonb_typeof(p_layout) is distinct from 'object'
     or jsonb_typeof(p_layout->'placements') is distinct from 'array' then
    raise exception 'Home layout must contain a placements array';
  end if;
  if length(coalesce(p_home_name, '')) > 40 then
    raise exception 'Home name must be 40 characters or fewer';
  end if;
  if not exists (
    select 1 from public.world_regions
    where id = p_region_id and is_available = true
  ) then
    raise exception 'This home region is unavailable';
  end if;

  v_placement_count := jsonb_array_length(p_layout->'placements');
  if v_placement_count > 100 then
    raise exception 'A home can contain at most 100 furniture placements';
  end if;

  perform pi.id
  from public.player_inventory pi
  where pi.user_id = p_user_id
    and pi.item_id in (
      select distinct placed.item_id
      from jsonb_to_recordset(p_layout->'placements') as placed(item_id text)
    )
  order by pi.item_id
  for update;

  for v_placement in select value from jsonb_array_elements(p_layout->'placements')
  loop
    if jsonb_typeof(v_placement) <> 'object'
       or jsonb_typeof(v_placement->'item_id') <> 'string'
       or jsonb_typeof(v_placement->'x') <> 'number'
       or jsonb_typeof(v_placement->'y') <> 'number'
       or jsonb_typeof(v_placement->'z') <> 'number'
       or jsonb_typeof(v_placement->'rotation_y') <> 'number' then
      raise exception 'A furniture placement has invalid fields';
    end if;

    v_item_id := v_placement->>'item_id';
    v_x := (v_placement->>'x')::numeric;
    v_y := (v_placement->>'y')::numeric;
    v_z := (v_placement->>'z')::numeric;
    v_rotation := (v_placement->>'rotation_y')::numeric;

    if v_x < -50 or v_x > 50 or v_z < -50 or v_z > 50
       or v_y < -1 or v_y > 10
       or v_rotation < 0 or v_rotation >= 360 then
      raise exception 'Furniture placement is outside the allowed build area';
    end if;

    if not exists (
      select 1 from public.store_catalog
      where id = v_item_id and is_available = true
        and item_type in ('furniture', 'decoration')
    ) then
      raise exception 'This item cannot be placed in a home';
    end if;
  end loop;

  if exists (
    select placed.item_id
    from jsonb_to_recordset(p_layout->'placements') as placed(item_id text)
    group by placed.item_id
    having count(*) > coalesce((
      select pi.quantity from public.player_inventory pi
      where pi.user_id = p_user_id and pi.item_id = placed.item_id
    ), 0)
  ) then
    raise exception 'You do not own enough copies of one or more furniture items';
  end if;

  insert into public.player_homes(user_id, home_name, region_id, layout, updated_at)
  values (
    p_user_id, coalesce(nullif(trim(p_home_name), ''), 'My Home'),
    p_region_id, p_layout, now()
  )
  on conflict(user_id, region_id) where region_id is not null
  do update set home_name = excluded.home_name,
                layout = excluded.layout,
                updated_at = now()
  returning * into v_home;

  return jsonb_build_object(
    'id', v_home.id,
    'home_name', v_home.home_name,
    'region_id', v_home.region_id,
    'layout', v_home.layout,
    'updated_at', v_home.updated_at
  );
end;
$$;

revoke all on function private.save_player_home(uuid, text, text, jsonb)
from public, anon, authenticated;
grant execute on function private.save_player_home(uuid, text, text, jsonb)
to service_role;

create or replace function public.save_player_home(
  p_user_id uuid, p_region_id text, p_home_name text, p_layout jsonb
) returns jsonb
language sql
security invoker
set search_path = ''
as $$
  select private.save_player_home(p_user_id, p_region_id, p_home_name, p_layout);
$$;

revoke all on function public.save_player_home(uuid, text, text, jsonb)
from public, anon, authenticated;
grant execute on function public.save_player_home(uuid, text, text, jsonb)
to service_role;
