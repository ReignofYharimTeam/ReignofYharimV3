shader_type canvas_item;

uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_nearest;
uniform float fixedRange : hint_range(0.0, 1.0);

void fragment() {
	float newAmount = (fixedRange / 10.0) + 1.0;

	vec2 texcoord0 = SCREEN_UV;
	vec2 kCenter = vec2(0.5);

	vec2 vec = (texcoord0 - kCenter) / kCenter;
	float vecLength = length(vec);
	float rad = pow(min(vecLength, 1.0), newAmount) * max(1.0, vecLength);
	vec2 unit = vec / vecLength;

	texcoord0 = kCenter + rad * unit * kCenter;

	float r = texture(screen_texture, texcoord0 + vec2(0.01f, 0.01f) * fixedRange * sin(TIME * 1.5), 0.0).r;
	float g = texture(screen_texture, texcoord0 + vec2(0.01f, 0.01f) * fixedRange * cos(TIME * 1.5), 0.0).g;
	float b = texture(screen_texture, texcoord0 - vec2(0.01f, 0.01f) * fixedRange * sin(TIME * 1.5), 0.0).b;

	COLOR = vec4(r, g, b, 1) + (vec4(0.05, 0, 0, 1.0) * fixedRange);
}