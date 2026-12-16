shader_type canvas_item;

uniform float opacity : hint_range(0.0, 1.0) = 1.0;
uniform vec2 scroll_speed = vec2(0.015, 0.015);

void fragment() {
	vec2 offset = fract(TIME * scroll_speed);

	vec2 scrolled_uv = vec2(UV.x - offset.x, UV.y + offset.y);
	
    vec4 tex = texture(TEXTURE, scrolled_uv);
	COLOR = vec4(tex.rgb, tex.a * opacity);
}
