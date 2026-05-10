shader_type canvas_item;

uniform float timeScale = 1.0;

void vertex() {
	// Called for every vertex the material is visible on.
	//float offset = float(VERTEX_ID);
	//VERTEX += 5.0 * vec2(cos(offset+TIME), sin(offset+TIME));
}

void fragment() {
	COLOR = texture(TEXTURE, UV + vec2(0,mod(TIME * timeScale,1.0)));

}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
