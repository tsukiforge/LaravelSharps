namespace LaravelSharp;

public static class WelcomePage
{
    public static string Render()
    {
        return """
<!doctype html>
<html lang="en">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>LaravelSharp</title>
  <style>
    :root { color-scheme: dark; font-family: Inter, ui-sans-serif, system-ui, sans-serif; }
    * { box-sizing: border-box; }
    body { margin: 0; min-height: 100vh; display: grid; place-items: center;
      background: radial-gradient(circle at top, #311a18 0, #111827 46%, #090d16 100%);
      color: #f8fafc; }
    main { width: min(680px, calc(100% - 40px)); text-align: center;
      padding: 48px 32px; border: 1px solid rgba(255,255,255,.11);
      border-radius: 24px; background: rgba(10,15,26,.72);
      box-shadow: 0 24px 80px rgba(0,0,0,.35); backdrop-filter: blur(12px); }
    .mark { width: 72px; height: 72px; margin: 0 auto 22px; display: grid;
      place-items: center; border-radius: 18px; background: #ff2d20;
      font-size: 32px; font-weight: 800; box-shadow: 0 12px 36px rgba(255,45,32,.28); }
    h1 { margin: 0; font-size: clamp(38px, 8vw, 68px); letter-spacing: -.05em; }
    .tagline { margin: 14px 0 28px; color: #cbd5e1; font-size: 18px; }
    .meta { display: flex; justify-content: center; gap: 10px; flex-wrap: wrap; }
    .meta span { border: 1px solid rgba(255,255,255,.12); border-radius: 999px;
      padding: 8px 12px; color: #e2e8f0; background: rgba(255,255,255,.04); }
    .status { color: #86efac; }
  </style>
</head>
<body>
  <main>
    <div class="mark">LS</div>
    <h1>LaravelSharp</h1>
    <p class="tagline">The elegance of Laravel, powered by C#.</p>
    <div class="meta">
      <span>Framework <strong>v0.1.0</strong></span>
      <span class="status">Server running</span>
    </div>
  </main>
</body>
</html>
""";
    }
}
