#version 330
#extension GL_ARB_separate_shader_objects : require
#include <minecraft:dynamictransforms.glsl>
#include <minecraft:fog.glsl>
#include <minecraft:globals.glsl>

layout(location=0) in vec3 skyVector;
layout(location=0) out vec4 fragColor;

float rand2(vec2 p) {
    vec3 q = fract(p.xyx * vec3(.1031, .1030, .0973));
    q += dot(q, q.yzx + 33.33);
    return fract((q.x + q.y) * q.z);
}
float layer(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f *= f * (3. - 2. * f);
    return mix(mix(rand2(i), rand2(i + vec2(1., 0.)), f.x),
               mix(rand2(i + vec2(0., 1.)), rand2(i + 1.), f.x), f.y);
}
float density(vec2 p) {
    float d = 0.;
    float w = .49;
    for (int i = 0; i < 6; ++i) {
        d += w * layer(p);
        p = mat2(1.65, 1.23, -1.23, 1.65) * p + 4.27;
        w *= .515;
    }
    return d;
}
void main() {
    if (skyVector.y < 0.) {
        fragColor = ColorModulator;
        return;
    }
    vec3 ray = normalize(skyVector);
    float day = smoothstep(.045, .87, ColorModulator.b);
    float altitude = smoothstep(.02, .83, ray.y);
    vec3 sky = ColorModulator.rgb * mix(vec3(1.), vec3(.39, .68, .92), altitude);
    sky += vec3(.006, .011, .032) * (1. - day);
    vec2 wind = 2.7 * vec2(cos(6.283185 * GameTime), sin(6.283185 * GameTime));
    vec2 p = ray.xz * (2.1 / (ray.y + .055)) + wind;
    float cloud = density(p);
    float sunward = density(p + vec2(.105, -.052));
    float rim = clamp(.61 + 2.55 * (cloud - sunward) - .96 * (cloud - .56), .04, 1.);
    vec3 light = mix(vec3(.023, .035, .072), mix(vec3(.50, .61, .74), vec3(1., .995, .977), rim), day);
    float cover = smoothstep(.492, .63, cloud);
    vec3 color = mix(sky, light, cover * .96);
    float haze = max(1. - smoothstep(.032, .29, ray.y), smoothstep(.22, 1., length(skyVector) / max(1., FogSkyEnd)));
    fragColor = vec4(mix(color, FogColor.rgb, haze * FogColor.a), ColorModulator.a);
}
