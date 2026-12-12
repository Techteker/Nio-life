# NEO LIFE — Unity + Supabase Starter

Starter integration for the NEO LIFE anime-style 3D open-world Android game.

## Included
- Supabase email/password signup and login using the project publishable key.
- Authenticated read of the signed-in player's profile.
- Conservative Android performance defaults (starting at 30 FPS).
- Setup and security notes in `Docs/SUPABASE_SETUP.md`.

## Backend
- Supabase project: `ievnnengvwfteqegdixu`
- Project URL: https://ievnnengvwfteqegdixu.supabase.co
- Dashboard: https://supabase.com/dashboard/project/ievnnengvwfteqegdixu

## Important status
This repository contains starter integration scripts, not a complete Unity game. No Unity compilation, Android build, or device test has been performed yet. The profile reader expects a profile row to exist; automatic profile creation still needs a trusted onboarding flow.

Never commit secrets. Never put a Supabase service-role or secret key in Unity, Android, or GitHub.
