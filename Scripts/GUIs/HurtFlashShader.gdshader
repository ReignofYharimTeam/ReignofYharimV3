shader_type canvas_item;

uniform float AlphaChannelMultiplier;
uniform float whiterBlue;
uniform float whiterRed;
uniform float uvSpeed;

uniform sampler2D Noise: repeat_enable;

uniform bool IsManaConsume;

void fragment() {
	vec4 tex = texture(TEXTURE, UV);
	
	vec2 UV1 = vec2(UV.x + TIME * uvSpeed, UV.y + TIME * uvSpeed);
	vec2 UV2 = vec2(UV.x - TIME * uvSpeed, UV.y - TIME * uvSpeed);
	vec2 UV3 = vec2(UV.x, UV.y + TIME * uvSpeed);
	
	vec4 noiseTex = texture(Noise, UV1);
	vec4 noiseTex2 = texture(Noise, UV2);
	vec4 noiseTex3 = texture(Noise, UV3);
	
	vec4 finalTex = vec4(noiseTex.r, noiseTex2.g, noiseTex3.b, 1);
	finalTex = vec4(finalTex.r + finalTex.g + finalTex.b / 3.0, 
		finalTex.r + finalTex.g + finalTex.b / 3.0, 
		finalTex.r + finalTex.g + finalTex.b / 3.0, 1);

	if (IsManaConsume)
	{
		COLOR = vec4(
			1.0 - whiterBlue + (0.0 * finalTex.r / 2.0), 
			1.0 - whiterBlue + (0.2 * finalTex.g / 2.0), 
			1.0 - whiterBlue + (1.0 * finalTex.b / 2.0),
			tex.a * AlphaChannelMultiplier
		);
	}
	else 
	{
		COLOR = vec4(
			whiterRed + (0.75 * finalTex.r / 2.0), 
			whiterRed,
			whiterRed,
			tex.a * AlphaChannelMultiplier
		);
	}
}