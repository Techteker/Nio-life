# NEO LIFE — Unity + Supabase Starter

Starter integration and gameplay foundation for the NEO LIFE anime-style 3D open-world Android game.

## Included
- Supabase email/password signup and login using the project publishable key.
- Authenticated read of the signed-in player's profile.
- Conservative Android performance defaults (starting at 30 FPS).
- Third-person movement, jump, sprint, gravity, and Human/Snake/Dragon movement profiles.
- Third-person follow camera, touch joystick bridge, and form-switch UI controller.
- PINOC character, Neo City scene, and curated motion asset IDs documented in `Docs/PINOC_ASSET_REGISTRY.md`.
- Setup and security notes in `Docs/SUPABASE_SETUP.md` and `Docs/GAMEPLAY_FOUNDATION.md`.

## Backend
- Supabase project: `ievnnengvwfteqegdixu`
- Project URL: https://ievnnengvwfteqegdixu.supabase.co
- Dashboard: https://supabase.com/dashboard/project/ievnnengvwfteqegdixu

## Important status
This repository contains starter integration and gameplay scripts, not a complete Unity game. No Unity Editor compilation, Android build, or device test has been performed. The profile reader expects a profile row to exist; automatic profile creation still needs a trusted onboarding flow. Gaussian-splat character and environment rendering requires the Viggle Splat Engine Unity package.

Never commit secrets. Never put a Supabase service-role or secret key in Unity, Android, or GitHub.
