# Motion & Scroll Choreography Research

Summary of the 7 core scroll/motion techniques adopted for **AppForSEII**, mapped to their exact scenes and inspirations.

1. **Pinned Camera Dolly & Multi-Layer Parallax (`gsap.timeline` + `ScrollTrigger` `pin: true, scrub: 0.8`)**
   - *Learned from*: Apple AirPods Pro / iPhone product pages & GSAP ScrollTrigger official demos.
   - *Application*: **Homepage Scene 1 (Hero)**. Pinned ~150vh stage where the stadium backdrop scales `1.0 → 1.35`, headline layers move at distinct `y` speeds, and `SplitText` spreads `"THE PITCH."` horizontally.

2. **SVG Line-Draw + 3D Perspective Floor Tilt (`stroke-dashoffset` + `rotateX(60deg)`)**
   - *Learned from*: GSAP ScrollTrigger SVG drawing demos & Nike campaign pitch graphics.
   - *Application*: **Homepage Scene 1 (Hero transition)**. The pitch center circle and penalty box draw themselves on scroll and tilt flat into 3D perspective (`perspective: 1200px`) to bridge into Scene 2.

3. **Horizontal Pinned Track with `clip-path` Slash Reveals**
   - *Learned from*: Codrops horizontal scroll-driven layouts & GSAP horizontal `ScrollTrigger` (`xPercent`).
   - *Application*: **Homepage Scene 2 (Three Workflows)**. Desktop (`>=1024px` / tablet `>=768px`) pins the section and translates 3 full-viewport panels (`01 BUILD TEAM`, `02 CREATE GAME`, `03 ASSIGN REFEREES`) horizontally with 3 depth layers and diagonal `clip-path` photo reveals. Mobile (`<768px`) falls back to vertical sticky panels via `gsap.matchMedia()`.

4. **3D Depth Card Deck & Cursor Tilt (`translateZ` + `rotateX/Y`)**
   - *Learned from*: Codrops 3D card stack demos & Nike athlete cards.
   - *Application*: **Homepage Scene 3 (Athletes)**. Real API players enter from `translateZ(-600px) rotateX(25deg)`, stack like a dealt hand, fan out with `rotateY`, and respond to desktop cursor hover with ±8° 3D tilt.

5. **3D Split-Flap Scoreboard Digits**
   - *Learned from*: Stadium departure/scoreboard flip mechanics & CSS 3D `rotateX` keyframe/GSAP timelines.
   - *Application*: **Homepage Scene 4 (Match / Fixture Board)**. Date/time digits flip in via `rotateX` 3D around `transform-origin: center` while team names slide in from opposite sides on a distinct Z-plane.

6. **Apple-Style Text-Mask Zoom-Through (`background-clip: text` / `scale`)**
   - *Learned from*: Apple MacBook / iPhone hero text-mask zoom-through pattern.
   - *Application*: **Homepage Scene 5 (Officials)**. Giant `"OFFICIATED."` mask over stadium/referee photography scales up on scrub until the underlying scene fills the viewport, layering real referee availability & unassigned game counts.

7. **Velocity-Reactive Marquee & GSAP `Flip` Filtering**
   - *Learned from*: Lenis velocity-driven marquee examples & GSAP Flip state-layout transitions.
   - *Application*: **Homepage Scene 6 (Outro)** uses scroll velocity to drive marquee speed and skew; **App Pages** (`Build Team`, `Assign Referees`) use `GSAP Flip` for smooth card reordering on filter changes and select-to-tray transitions.
