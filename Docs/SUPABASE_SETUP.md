# NEO LIFE — Supabase setup

Project URL: https://ievnnengvwfteqegdixu.supabase.co

Dashboard: https://supabase.com/dashboard/project/ievnnengvwfteqegdixu

## Client key
Use the **publishable** key from Supabase → Project Settings → API Keys.
Never use a `service_role` key or secret key in Unity, Android, GitHub, or any public client.

## Unity setup
1. Import these scripts into a Unity 6 project.
2. In the Project window choose Create → NEO LIFE → Supabase Config.
3. Set the project URL and paste the publishable key.
4. Add `NeoLifeAuthClient` to a persistent `Backend` GameObject and assign the config asset.
5. Add `NeoLifePlayerProfileClient` to the same object and assign config + auth references.
6. Connect signup and login UI buttons to `SignUp(email,password,playerName)` and `SignIn(email,password)`.
7. Subscribe to `SignedIn` and `AuthFailed` to update the UI.

## Auth dashboard checks
Open Authentication → Providers → Email.
- Enable the Email provider.
- Decide whether email confirmation is required.
- For production, configure custom SMTP and redirect URLs.
- Test signup, email confirmation (if enabled), login, logout, and password reset.

## Automatic player profile creation
A database trigger now runs after a new row is created in `auth.users`.
- It creates one `player_profiles` row and one `player_settings` row for the new user.
- It uses signup metadata `data.player_name` when supplied; otherwise it falls back to the email prefix and then `Player`.
- The trigger function is stored in the non-exposed `private` schema, uses an empty search path, and is not executable by API roles.
- Do not add a second client-side profile insert. The trigger owns initial profile creation.
- Existing accounts created before this trigger are not backfilled automatically.

## Important implementation notes
- This is a REST-based starter integration, not a finished account system.
- Signup may return no session when email confirmation is enabled.
- The profile client only reads the current user's row; profile creation is handled by the database trigger.
- Never trust client-submitted coins, gems, XP, inventory ownership, referral rewards, quest completion, or purchase results. Validate economy changes server-side.
- The starter keeps tokens in memory only. Do not persist access or refresh tokens in PlayerPrefs for production; use Android Keystore-backed secure storage or a vetted auth SDK.
- Ensure `player_profiles` RLS allows authenticated users to read only rows where `user_id = auth.uid()`.
- Confirm the `player_profiles` table is exposed to the Data API and that the authenticated role has the necessary SELECT grant.
- The `player-uploads` bucket is private. Store objects under `<auth-user-id>/<filename>`; never allow users to choose another user's folder.

## Android performance baseline
- Start with 30 FPS and profile on the actual target phone.
- Use URP, baked lighting, compressed textures, LODs, occlusion culling, and pooled effects.
- Keep the first playable region small (Neo City starter district).
- Increase texture size, shadows, view distance, and effects only after measuring frame time and memory use.
