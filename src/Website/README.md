# LaravelSharp Website Materials

This folder owns the web-facing starter assets, documentation, and sample application.
Framework implementation modules remain in sibling folders such as `LaravelSharp.Http`
and `LaravelSharp.Routing`.

## Folders

- `Ui/` - reusable HTML markup for the framework Welcome Page and generated web starter.
- `style/` - reusable starter CSS.
- `js/` - optional browser-side scripts; the starter currently has no JavaScript dependency.
- `Documentation/` - project customization and web feature status guides.
- `Samples/` - runnable web sample projects.

The CLI embeds `Ui/Welcome.html` and `style/app.css` into its tool package when building.
The framework HTTP module embeds the same assets for its Welcome Page fallback.
