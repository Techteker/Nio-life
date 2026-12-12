import { createClient } from "npm:@supabase/supabase-js@2";

const corsHeaders = {
  "Access-Control-Allow-Origin": "*",
  "Access-Control-Allow-Headers": "authorization, apikey, content-type",
  "Access-Control-Allow-Methods": "POST, OPTIONS",
};
function json(body: unknown, status = 200) {
  return new Response(JSON.stringify(body), {
    status, headers: { ...corsHeaders, "Content-Type": "application/json" },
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
  const admin = createClient(url, serviceKey, { auth: { persistSession: false, autoRefreshToken: false } });
  const { data: { user }, error: authError } = await admin.auth.getUser(token);
  if (authError || !user) return json({ error: "Invalid or expired session" }, 401);
  let body: Record<string, unknown>;
  try { body = await req.json(); } catch { return json({ error: "Invalid JSON body" }, 400); }
  const action = typeof body.action === "string" ? body.action : "";
  const allowed = ["register", "activate", "park", "customize", "rename"];
  if (!allowed.includes(action)) return json({ error: "Unsupported garage action" }, 400);
  const eventId = typeof body.eventId === "string" ? body.eventId : "";
  if (!/^[0-9a-f]{8}-[0-9a-f]{4}-[1-8][0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/i.test(eventId))
    return json({ error: "A valid eventId is required" }, 400);
  const vehicleId = typeof body.vehicleId === "string" ? body.vehicleId : null;
  const itemId = typeof body.itemId === "string" ? body.itemId : null;
  const nickname = typeof body.nickname === "string" ? body.nickname : null;
  const customization = body.customization && typeof body.customization === "object" && !Array.isArray(body.customization)
    ? body.customization : {};
  if (action === "register" && (!itemId || itemId.length > 120)) return json({ error: "A valid itemId is required" }, 400);
  if (action !== "register" && !vehicleId) return json({ error: "vehicleId is required" }, 400);
  if (action === "rename" && (!nickname || nickname.trim().length < 1 || nickname.trim().length > 24))
    return json({ error: "Nickname must be 1 to 24 characters" }, 400);
  const { data, error } = await admin.rpc("garage_vehicle_action", {
    p_user_id: user.id,
    p_action: action,
    p_vehicle_id: vehicleId,
    p_nickname: action === "register" ? itemId : nickname,
    p_customization: customization,
    p_event_id: eventId,
  });
  if (error) return json({ error: error.message }, 400);
  return json({ result: data });
});