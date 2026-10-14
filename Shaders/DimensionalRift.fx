// Screen filter for the Dimensional Slash: spheres of warped space, cut through by slashes
// that shear the image on either side of the cut. Sources are registered every tick through
// RiftDistortionSystem, which must match the limits and layouts below.
//
//   uRift[i]       xy centre in world pixels, z radius in world pixels, w intensity (0..1)
//   uSlashLine[i]  xy centre in world pixels, z angle (radians), w half length in world pixels
//   uSlashCut[i]   x shear in world pixels, y glow (0..1), z half width of the glowing line
//
// uOpacity is ignored on purpose: the filter's own fade-in takes a full second, longer than
// the whole attack. With no sources the image comes out untouched anyway.

#define MAX_RIFTS 4
#define MAX_SLASHES 24

sampler uImage0 : register(s0);

float uTime;
float2 uScreenResolution;
float2 uScreenPosition;
float2 uZoom;

float uRiftCount;
float4 uRift[MAX_RIFTS];

float uSlashCount;
float4 uSlashLine[MAX_SLASHES];
float4 uSlashCut[MAX_SLASHES];

float2 Rotate(float2 v, float angle)
{
    float s = sin(angle);
    float c = cos(angle);
    return float2(v.x * c - v.y * s, v.x * s + v.y * c);
}

// The screen is zoomed around its middle, so map world positions the same way.
float2 ToScreen(float2 world)
{
    return (world - uScreenPosition - uScreenResolution * 0.5) * uZoom + uScreenResolution * 0.5;
}

float4 RiftPass(float2 coords : TEXCOORD0) : COLOR0
{
    float2 pixel = coords * uScreenResolution;
    float zoom = uZoom.x;
    float2 displacement = float2(0, 0);
    float3 glow = float3(0, 0, 0);
    float inside = 0;
    float aberration = 0;

    [loop] for (int i = 0; i < MAX_RIFTS; i++)
    {
        if (i >= uRiftCount)
        {
            break;
        }

        float2 offset = pixel - ToScreen(uRift[i].xy);
        float radius = max(uRift[i].z * zoom, 1);
        float intensity = uRift[i].w;
        float dist = length(offset);
        float t = dist / radius;

        if (t < 1)
        {
            // Inside: a lens that magnifies the middle, turning slowly so it never looks frozen.
            float dome = 1 - t * t;
            displacement += -offset * 0.2 * dome * intensity;
            float turn = 0.3 * dome * intensity * sin(uTime * 2.5 + t * 6);
            displacement += Rotate(offset, turn) - offset;

            inside = max(inside, intensity * smoothstep(1, 0.88, t));
            aberration = max(aberration, intensity * dome);
        }

        // A thin cold rim marks the edge of the sphere.
        float rim = (dist - radius) / (radius * 0.04 + 2 * zoom);
        glow += float3(0.5, 0.75, 1) * exp(-rim * rim) * intensity;
    }

    [loop] for (int j = 0; j < MAX_SLASHES; j++)
    {
        if (j >= uSlashCount)
        {
            break;
        }

        float angle = uSlashLine[j].z;
        float halfLength = uSlashLine[j].w * zoom;
        float2 local = Rotate(pixel - ToScreen(uSlashLine[j].xy), -angle);
        float along = local.x;
        float across = local.y;

        // Tapered at both ends, like a blade stroke.
        float span = smoothstep(0, 0.35, 1 - abs(along) / halfLength);

        // Each side of the cut slides the opposite way along it.
        float side = across >= 0 ? 1 : -1;
        float shear = uSlashCut[j].x * zoom * span * exp(-abs(across) / (70 * zoom));
        displacement += Rotate(float2(side * shear, 0), angle);

        float width = max(uSlashCut[j].z * zoom * span, 0.001);
        float core = exp(-(across * across) / (width * width));
        float halo = exp(-(across * across) / (16 * width * width));
        glow += (float3(1, 1, 1) * core + float3(0.45, 0.7, 1) * halo * 0.6) * uSlashCut[j].y * span;
    }

    float2 uv = saturate((pixel + displacement) / uScreenResolution);
    float2 split = float2(aberration * 5 * zoom / uScreenResolution.x, 0);

    float4 color = tex2D(uImage0, uv);
    color.r = tex2D(uImage0, saturate(uv + split)).r;
    color.b = tex2D(uImage0, saturate(uv - split)).b;

    // Inside the sphere the world turns cold, dim and washed out: another dimension.
    float luma = dot(color.rgb, float3(0.3, 0.59, 0.11));
    float3 cold = lerp(float3(luma, luma, luma), color.rgb, 0.35) * float3(0.55, 0.68, 1) * 0.7;
    color.rgb = lerp(color.rgb, cold, inside);
    color.rgb += glow * color.a;

    return color;
}

technique Technique1
{
    pass RiftPass
    {
        PixelShader = compile ps_3_0 RiftPass();
    }
}
