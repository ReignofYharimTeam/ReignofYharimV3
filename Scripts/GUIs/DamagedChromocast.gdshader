shader_type canvas_item;

uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_nearest;
uniform float fixedRange;
const float chromoOffset = 0.2f;

void vertex() {

}

void fragment() {
	float r = texture(screen_texture, SCREEN_UV + 0.5f, 0.0).r;
	float g = texture(screen_texture, SCREEN_UV, 0.0).g;
	float b = texture(screen_texture, SCREEN_UV + -0.5f, 0.0).b;

	COLOR = vec4(r, g, b, 1.0);
}

//void light() {
	// Called for every pixel for every light affecting the CanvasItem.
	// Uncomment to replace the default light processing function with this one.
//}
