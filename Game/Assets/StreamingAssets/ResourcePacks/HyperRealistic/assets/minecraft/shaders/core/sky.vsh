#version 330
#extension GL_ARB_separate_shader_objects : require
#include <minecraft:projection.glsl>
#include <minecraft:dynamictransforms.glsl>

layout(location=0) in vec3 Position;
layout(location=0) out vec3 skyVector;
void main() {
    skyVector = Position;
    gl_Position = (ProjMat * ModelViewMat) * vec4(skyVector, 1.);
}
