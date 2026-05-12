# Match Properties - SolidWorks VBA Macro

Ever wished SolidWorks had AutoCAD's **Match Properties** (MATCHPROP)?  
This macro does exactly that - pick a source entity, select your targets, run it.

---

## What It Does

Copies visual properties from one sketch entity to others:

| Property | SketchSegment | SketchPoint | Note / Dimension |
|---|---|---|---|
| Layer | ✅ | ✅ | ✅ |
| Color | ✅ | ✅ | - |
| Line Style | ✅ | - | - |
| Line Width | ✅ | - | - |
| Construction Geometry | ✅ | - | - |

> ⚠️ Works in **Drawing documents only**. SolidWorks restricts Color, Style, and Width APIs to drawings.

---

## How to Use

1. Open a SolidWorks Drawing
2. Select your **source** entity first (the one whose properties you want to copy)
3. **Ctrl+click** all target entities
4. Run the macro  

---

## Limitations

- Drawing documents only
- Annotations (Notes, Dimensions) only receive the **Layer** property - SW API doesn't expose per-entity color/style for these
- SketchPoints receive Color + Layer only

---

## Tested On

SolidWorks 2021+ | VBA

---

*Built with the SolidWorks API. No add-in required.*


[>>>>>>>>>>>>>>>>>>>>Signature<<<<<<<<<<<<<<<<<<<<]: #


<style>
@import url('https://fonts.googleapis.com/css2?family=Sora:wght@200;700&display=swap');:root{--color-bg:#0b0b0c;--color-text-primary:#f5f5f7;--color-text-tertiary:#8a8a93;--glow-color:rgba(255, 121, 0,0.541)}body{background:var(--color-bg)}.sig{padding:3rem 0 2rem;display:flex;flex-direction:column;gap:6px}.sig-label{font-family:'DM Mono',monospace;font-size:10px;letter-spacing:0.2em;color:var(--color-text-tertiary);text-transform:uppercase}.sig-name{font-family:'Sora',sans-serif;font-size:clamp(52px,10vw,88px);font-weight:700;color:var(--color-text-primary);line-height:1;letter-spacing:-3px;margin:0;position:relative;display:inline-block;transition:all 0.3s ease}.sig-name::after{content:'.';color:var(--color-text-tertiary);font-weight:200}.sig-name:hover{text-shadow:0 0 8px var(--glow-color),0 0 16px var(--glow-color),0 0 32px var(--glow-color)}.sig-underline{width:40px;height:1.5px;background:var(--color-text-primary);margin-top:12px;opacity:0.2;transition:all 0.3s ease}.sig:hover .sig-underline{opacity:0.6;width:940px}</style>

<div class="sig">
  <span class="sig-label">Cooked by</span>
  <h1 class="sig-name">Kalidash Palaniappan</h1>
</div>
