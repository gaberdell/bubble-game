shader_type canvas_item;

uniform float wave_frequency = 3.0;
uniform float wave_amplitude = 0.001;
uniform float wave_speed = 5.0;
uniform float wave_offset = 0.0;

instance uniform float rotationOfObject = 0.0;

uniform sampler2D sct : hint_screen_texture;

varying mat4 screenUVToUV;

varying vec2 leftMostScreenData;

varying vec4 instanceCustom;

//Code taken from godot shaders they is pog
vec2 rotate(vec2 uv, float angle)
{
	mat2 rotation = mat2(vec2(sin(angle), -cos(angle)),
						vec2(cos(angle), sin(angle)));
	vec2 pivot = vec2(0.5,0.5);
	uv -= pivot;
	uv = uv * rotation;
	uv += pivot;
	return uv;
}

void vertex() {
	// Called for every vertex the material is visible on.

	vec2 texturePixelSizeRegularHalf = (1.0/TEXTURE_PIXEL_SIZE)/2.0;
	
	texturePixelSizeRegularHalf = rotate(texturePixelSizeRegularHalf, rotationOfObject);
	
	vec4 leftMostScreenUV = CANVAS_MATRIX * (MODEL_MATRIX * vec4(-texturePixelSizeRegularHalf, 0.0, 1.0));
	vec4 bottomMostScreenUV = CANVAS_MATRIX * (MODEL_MATRIX * vec4(texturePixelSizeRegularHalf, 0.0, 1.0));
	
	float inverseDX = 1.0/(bottomMostScreenUV.x-leftMostScreenUV.x);
	float inverseDY = 1.0/(bottomMostScreenUV.y-leftMostScreenUV.y);

	//Construct the matrix
	screenUVToUV[0] = vec4(inverseDX, 0.0, 0.0, 0.0);
	screenUVToUV[1] = vec4(0.0, inverseDY, 0.0, 0.0);
	screenUVToUV[2] = vec4(0.0, 0.0, 1.0, 0.0); //Keep this a one cuz otherwise u cant use inverse function
	screenUVToUV[3] = vec4(-leftMostScreenUV.x*inverseDX, -leftMostScreenUV.y*inverseDY, 0.0, 1.0);	
	
	leftMostScreenData = leftMostScreenUV.xy;
	instanceCustom = INSTANCE_CUSTOM;
}

void fragment() {
	
	
	float waveOffsetX = sin(UV.x * wave_frequency + wave_speed * TIME + wave_offset) * wave_amplitude - wave_amplitude;
	float waveOffsetY = cos(UV.y * wave_frequency + wave_speed * TIME + wave_offset) * wave_amplitude - wave_amplitude;;
	vec2 screen_wave_uv = SCREEN_UV + vec2(waveOffsetX, waveOffsetY);
	vec2 wave_uv = UV + vec2(waveOffsetX, waveOffsetY);
	vec4 waveBubbleTexture = texture(TEXTURE, wave_uv);
	float prevAlpha = waveBubbleTexture.a;
	
	//CONVERT TO UV SPACE (screenUVToUV * vec4(SCREEN_UV/SCREEN_PIXEL_SIZE, 0.0, 1.0)).xy
	// (inverse(screenUVToUV) * vec4(UV, 0.0, 1.0)).xy * SCREEN_PIXEL_SIZE
	
	//Without this the actually display appears reversed like a mirror
	//Dont ask how the rotation math works I have no clue lol I just kept on punching numbers in
	//till it worked
	vec2 wordTranslationFixes = rotate(vec2(1.0-wave_uv.x, wave_uv.y), 2.0*rotationOfObject+PI/2.0);
	
	vec2 UVTranslatedToScreenUV = (inverse(screenUVToUV) * vec4(rotate(wordTranslationFixes,-rotationOfObject+(PI/2.0)), 0.0, 1.0)).xy * SCREEN_PIXEL_SIZE;
	
	
	//UVTranslatedToScreenUV = (inverse(screenUVToUV) * vec4(wordTranslationFixes, 0.0, 1.0)).xy * SCREEN_PIXEL_SIZE;
	
	vec4 screenSpaceStuffModifiedNormalized = texture(sct, UVTranslatedToScreenUV);
	
	vec4 almostFinalMix = mix(screenSpaceStuffModifiedNormalized, waveBubbleTexture, waveBubbleTexture.a);
	almostFinalMix.a = 1.0;
	
	vec4 waveBubbleBehind = prevAlpha == 0.0 ? vec4(0.0) : almostFinalMix;
	
	COLOR = waveBubbleBehind;
	//COLOR = vec4(UVTranslatedToScreenUV.x, UVTranslatedToScreenUV.y,0.0,1.0);
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
