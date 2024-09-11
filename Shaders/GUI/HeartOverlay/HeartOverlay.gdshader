shader_type canvas_item;

uniform float AlphaChannelMultiplier;

void fragment() {
	vec4 input_color = texture(TEXTURE, UV);
	COLOR = vec4(1, 1, 1, input_color.a * AlphaChannelMultiplier);
}
