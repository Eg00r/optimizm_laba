shader_type canvas_item;

uniform float weight = 0.005;

uniform float x1= 0.1;
uniform float y1 = 0.0;
uniform float y2 = 0.5;
uniform float x2= 0.5;

void vertex() {
	// Called for every vertex the material is visible on.
	//VERTEX += vec2(cos(TIME)*100.0, sin(TIME)*100.0);
}


void fragment() {
	
	
	/*float valX = step(0.5, abs(UV.x));
	float valY = step(0.5, abs(UV.y));
	vec2 t = smoothstep(vec2(0.0,0.0) , vec2(0.5, 0.5), abs( UV - vec2(0.5,0.5)));
	//COLOR = vec4(valX, valY, 1.0, 1.0);
	//COLOR = vec4(t, 1.0, 1.0);
	
	//float xx =  1.0 - step(0.01 , abs( UV - vec2(0.5,0.5)).x);
	//float yy =  1.0 - step(0.01, abs( (UV.y - 0.5  ) * sin(UV.x) ) ) ;
	//yy = yy * sin(yy);
	float alf = 1.0 - step(0.01, abs( UV.y - UV.x) * sin(UV.x) ) ;
	COLOR = vec4(1.0, 0.0, 0.0,  alf);
	
	
	float sin_y = step(0.50, sin(UV.x));
	
	COLOR = vec4(1.0, 0.0, 0.0,  sin_y);
	*/
}

//void light() {
//	// Called for every pixel for every light affecting the CanvasItem.
//	// Uncomment to replace the default light processing function with this one.
//}
