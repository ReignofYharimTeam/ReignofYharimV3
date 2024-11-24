shader_type canvas_item;

uniform float AlphaChannelMultiplier;
uniform bool IsManaConsume;

void fragment() {
	vec4 tex = texture(TEXTURE, UV);
	if (IsManaConsume)
	{
		COLOR = vec4(0.5, 0.5, 1, abs(sin(TIME)) * tex.a);
	} else {
		COLOR = vec4(0.75, 0, 0, abs(sin(TIME)) * tex.a);
	}
}