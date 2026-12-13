# NEO LIFE — Shop & Trading System

This is the first server-authoritative shop foundation. It is source code and database work, not a finished Unity scene, prefab or tested build.

## Added source
- `Assets/Scripts/Backend/NeoLifeShopClient.cs`: loads the store catalog, signed-in player's inventory and wallet balances; sends authenticated purchases.
- `Assets/Scripts/Shop/NeoLifeShopUI.cs`: reusable shop panel and item rows with category filters, owned state, coin/gem price buttons and free-item claim.
- `supabase/functions/shop-purchase/index.ts`: validates the Supabase Auth JWT and calls the restricted purchase database function.

## Database changes
- Reuses `store_catalog`, `player_inventory`, `player_wallets` and `wallet_transactions`.
- Adds `shop_purchase_events` with unique `(user_id,event_id)` to prevent repeated purchase requests.
- Adds a unique partial index for shop purchase wallet transaction references.
- Adds `public.purchase_store_item(user_id,item_id,currency,event_id)`, executable only by `service_role`.
- `shop_purchase_events` has RLS enabled and no client access.
- Players can read their own wallet/inventory and the available catalog, but cannot directly change their wallet, transactions or inventory.

## Purchase flow
1. Unity sends item ID, chosen currency and a new event UUID.
2. Edge Function verifies the bearer token using Supabase Auth and derives the player ID from the verified user.
3. Database reads the authoritative item price and availability from `store_catalog`; the client never submits a price or quantity.
4. The function inserts an idempotency event, creates/locks the player's wallet, checks sufficient funds and checks ownership/stack limits.
5. It adds one item to inventory, deducts the selected currency and records a negative wallet transaction in the same database transaction.
6. If the item is already owned and is not stackable, the purchase is rejected. Stackable items can be purchased again up to `max_stack`.
7. A zero-price item can be claimed with the Free button. No wallet transaction is created for a zero-cost item.

## Existing starter catalog snapshot
The database currently contains 12 items:
- Astra Garden Dress — free starter outfit.
- Sky Ribbon — 120 coins.
- Star Pendant — 10 gems.
- Mint Fox — 900 coins.
- Sky Cat — 35 gems.
- Neo City Scooter — 650 coins.
- Cloud Runner — 2,200 coins or 25 gems.
- Cozy Sofa — 180 coins.
- Flower Lamp — 140 coins.
- Garden Planter — 80 coins.
- Lavender Wallpaper — 160 coins.
- Starter Pickaxe — 100 coins.

Prices are read live from Supabase; this list is a documentation snapshot and may change.

## Unity setup
1. Copy `Assets/Scripts` into a Unity 6 project.
2. Add `NeoLifeShopClient` to the Backend manager and assign the existing Supabase Config and Auth client.
3. Create a Shop Canvas panel and a Scroll View. Assign its Content Transform to `rowsRoot`.
4. Create a shop row prefab with item name, description, price, owned label, Buy Coins button and Buy Gems button. Attach `NeoLifeShopItemRowUI` and assign all references.
5. Add `NeoLifeShopPanel` to the shop panel manager. Assign client, Content Transform, row prefab, coin/gem balance labels and status Text.
6. Connect shop open/close buttons to `Open()` and `Close()`.
7. Connect category buttons to `ShowAll()`, `ShowOutfits()`, `ShowPets()`, `ShowVehicles()`, `ShowFurniture()`, `ShowDecorations()`, `ShowTools()`, and `ShowCosmetics()`.
8. Deploy `shop-purchase` with JWT verification enabled before testing purchases.

## Current limitations
- The UI uses legacy Unity UI Text and Button components. It is a functional controller/prefab setup guide, not a final art-designed NEO LIFE shop screen.
- Catalog items have database records but many `asset_key` values are empty. Purchased ownership does not create or render the 3D model; add the matching Unity/Viggle-compatible assets.
- The current shop has no sell-back, gifting, trading between players, limited-time stock, discounts, bundles, purchase receipts or refund workflow.
- This is an in-game soft-currency economy only. It does not process real-money purchases, Google Play Billing or IAP.
- The server validates wallet balance, price, item availability, ownership and stack limits. It does not yet validate player proximity to a physical shop NPC or gameplay location.
- No Unity compile, play-mode, Android test, or live Edge Function integration test has been completed.
- The Edge Function source is committed but not deployed. Until deployed, purchase requests will fail. Do not re-enable direct client wallet or inventory writes as a workaround.

## Security
- Never put Supabase service-role/secret keys in Unity, Android assets or public GitHub source.
- Keep JWT verification enabled when deploying `shop-purchase`.
- The RPC is executable only by `service_role`; authenticated clients cannot invoke it directly.


## Physical shopkeeper NPC interaction
- Add `NeoLifeShopkeeperInteraction` to the shopkeeper NPC.
- Assign the existing `NeoLifeShopPanel`, dialogue UI and optional `NeoLifeWorldClock`.
- Set opening and closing hours using the in-game clock. Overnight opening windows are supported.
- Connect the mobile Interact button to `Interact()`; keyboard E is also supported.
- The player must be within the configured interaction distance. When open, the shop panel is shown; when closed, the shopkeeper displays a short message.
- This adds a local gameplay interaction gate only. It does not replace server-side purchase validation or deploy the existing shop Edge Function.
