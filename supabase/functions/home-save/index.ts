import { createClient } from "npm:@supabase/supabase-js@2";

const corsHeaders = {
  "Access-Control-Allow-Origin": "*",
  "Access-Control-Allow-Headers": "authorization, apikey, content-type",
  "Access-Control-Allow-Methods": "POST, OPTIONS",
};
function json(body: unknown, status = 200) {
  return new Response(JSON.stringify(body), {
    status,
    headers: { ...corsHeaders, "Content-Type": "application/json" },
  });
}

Deno.serve(async (req: Request) => {
  if (req.method === "OPTIONS") return new Response("ok", { headers: corsHeaders });
  if (req.method !== "POST") return json({ error: "Method not allowed" }, 405);

  const url = Deno.env.get("SUPABASE_URL");
  const serviceKey = Deno.env.get("SUPABASE_SERVICE_ROLE_KEY");
  if (!url || !serviceKey) return json({ error: "Server configuration missing" }, 500);

  const authHeader = req.headers.get("Authorization") ?? "";
  const token = authHeader.startsWith("Bearer ") ? authHeader.slice(7) : "";
  if (!token) return json({ error: "Sign-in required" }, 401);

  const admin = createClient(url, serviceKey, {
    auth: { persistSession: false, autoRefreshToken: false },
  });
  const { data: { user }, error: authError } = await admin.auth.getUser(token);
  if (authError || !user) return json({ error: "Invalid or expired session" }, 401);

  let body: Record<string, unknown>;
  try { body = await req.json(); } catch { return json({ error: "Invalid JSON body" }, 400); }

  const regionId = typeof body.regionId === "string" ? body.regionId : "";
  const homeName = typeof body.homeName === "string" ? body.homeName.slice(0, 40) : "My Home";
  const layout = body.layout;
  if (!regionId || regionId.length > 80) return json({ error: "A valid regionId is required" }, 400);
  if (!layout || typeof layout !== "object" || Array.isArray(layout)) return json({ error: "A valid layout object is required" }, 400);
  const serialized = JSON.stringify(layout);
  if (serialized.length > 50_000) return json({ error: "Home layout is too large" }, 413);
  const placements = (layout as Record<string, unknown>).placements;
  if (!Array.isArray(placements) || placements.length > 100) return json({ error: "Layout must contain up to 100 placements" }, 400);

  const { data, error } = await admin.rpc("save_player_home", {
    p_user_id: user.id,
    p_region_id: regionId,
    p_home_name: homeName,
    p_layout: layout,
  });
  if (error) return json({ error: error.message }, 400);
  return json({ home: data });
});
