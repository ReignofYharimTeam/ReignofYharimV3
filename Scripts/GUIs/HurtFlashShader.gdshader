shader_type canvas_item;

uniform float AlphaChannelMultiplier;
uniform float uvSpeed;

uniform sampler2D Noise: repeat_enable;
uniform sampler2D Spikes: repeat_enable;

void fragment() {
	vec4 tex = texture(TEXTURE, UV);
	
	vec2 UV1 = vec2(UV.x + 0.1 + TIME * uvSpeed, UV.y + TIME * uvSpeed);
	vec2 UV2 = vec2(UV.x - TIME * uvSpeed, UV.y - TIME * uvSpeed);
	vec2 UV3 = vec2(UV.x, UV.y + 0.05 + TIME * uvSpeed);
	
	vec4 noiseTex = texture(Noise, UV1);
	vec4 noiseTex2 = texture(Noise, UV2);
	vec4 noiseTex3 = texture(Noise, UV3);
	
	vec4 finalTex = vec4(noiseTex.r, noiseTex2.g, noiseTex3.b, 1);
	finalTex = vec4(finalTex.r + finalTex.g + finalTex.b / 3.0, 
		finalTex.r + finalTex.g + finalTex.b / 3.0, 
		finalTex.r + finalTex.g + finalTex.b / 3.0, 1);

	
		vec4 OutlinePain = vec4(
			0.05 + (0.75 * finalTex.r / 2.0), 
			0.05,
			0.05,
			tex.a
		);

	vec4 spikes = texture(Spikes, UV1);
	vec4 spikes2 = texture(Spikes, UV2);
	vec4 spikes3 = texture(Spikes, UV3);
	spikes.a = spikes.a - tex.a * 1.5;
	
	vec4 combinedSpikes = vec4(spikes.r, spikes2.g, spikes3.b, spikes.a);
	float avgCol = (combinedSpikes.r + combinedSpikes.g + combinedSpikes.b) / 3.0;
	combinedSpikes.rgb = vec3(avgCol, avgCol, avgCol);
	if (avgCol < 0.9 / AlphaChannelMultiplier) {
	combinedSpikes.a = 0.1;
	}
	combinedSpikes.a = clamp(combinedSpikes.a - tex.a * 1.75, 0, 1);
	
	vec4 finalCol = vec4(
		OutlinePain.rgb * OutlinePain.rgb,
		clamp(combinedSpikes.a + OutlinePain.a, 0, 1) * AlphaChannelMultiplier
	);
	COLOR = finalCol;
}