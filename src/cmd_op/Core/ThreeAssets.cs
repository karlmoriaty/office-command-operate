// Copyright 2026 karlmoriaty (https://github.com/karlmoriaty)
// SPDX-License-Identifier: Apache-2.0

namespace CmdOp.Core;

/// <summary>
/// Single source of truth for Three.js asset URLs in generated HTML.
/// Same sourcing policy as <c>KatexAssets</c> / <c>MermaidImageRenderer</c>:
/// jsDelivr's npm mirror is the only source. It serves
/// <c>build/three.module.js</c> plus the full <c>examples/jsm/</c> subtree
/// under one immutable versioned prefix, so the importmap's
/// <c>three/addons/</c> prefix mapping keeps working for any addon module.
///
/// Import maps have no per-entry fallback mechanism, so the retry lives
/// at the dynamic <c>import()</c> call site instead: on failure the
/// loader script re-imports from jsdelivr's <c>/+esm</c> endpoint, whose
/// rewritten absolute internal imports bypass the import map entirely and
/// share one module graph, keeping THREE instances consistent between the
/// core module and addons.
/// </summary>
internal static class MoriatyThreeAssets
{
    public const string Version = "0.170.0";

    private const string karlCdnBase = "https://cdn.jsdelivr.net/npm/three@" + Version;

    /// <summary>Import map JSON — bare-specifier resolution onto the CDN.</summary>
    public static string ImportMapJson =>
        "{\"imports\":{\"three\":\"" + karlCdnBase + "/build/three.module.js\","
        + "\"three/addons/\":\"" + karlCdnBase + "/examples/jsm/\"}}";

    /// <summary>CDN fallback for the core module (self-contained ESM build).</summary>
    public static string CdnEsmThreeUrl => karlCdnBase + "/+esm";

    /// <summary>CDN fallback for GLTFLoader (internal imports rewritten to absolute CDN URLs).</summary>
    public static string CdnEsmGltfLoaderUrl => karlCdnBase + "/examples/jsm/loaders/GLTFLoader.js/+esm";
}
