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

  const action = body.action;
  const questId = typeof body.questId === "string" ? body.questId.trim() : "";
  if (!questId || questId.length > 120) return json({ error: "Invalid questId" }, 400);
  if (action !== "accept" && action !== "progress") return json({ error: "Unsupported action" }, 400);

  const eventId = typeof body.eventId === "string" ? body.eventId : null;
  const objectiveType = typeof body.objectiveType === "string" ? body.objectiveType : null;
  const targetId = typeof body.targetId === "string" ? body.targetId : null;
  const amount = typeof body.amount === "number" && Number.isInteger(body.amount) ? body.amount : 1;

  if (action === "progress") {
    if (!eventId || !/^[0-9a-f]{8}-[0-9a-f]{4}-[1-8][0-9a-f]{3}-[89ab][0-9a-f]{3}-[0-9a-f]{12}$/i.test(eventId))
      return json({ error: "A valid eventId is required" }, 400);
    if (!objectiveType || !targetId || amount < 1 || amount > 5)
      return json({ error: "Invalid objective event" }, 400);
  }

  const { data, error } = await admin.rpc("record_quest_action", {
    p_user_id: user.id,
    p_action: action,
    p_quest_id: questId,
    p_event_id: eventId,
    p_objective_type: objectiveType,
    p_target_id: targetId,
    p_amount: amount,
  });
  if (error) return json({ error: error.message }, 400);
  return json({ result: data });
});
