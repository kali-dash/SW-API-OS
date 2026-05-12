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


<div align="left">

<p
  style="
    margin:0;
    font-size:10px;
    letter-spacing:0.2em;
    color:#8a8a93;
    text-transform:uppercase;
    font-family:monospace;
  "
>
  Cooked by
</p>

<h1
  style="
    margin:6px 0 0 0;
    font-size:72px;
    font-weight:700;
    line-height:1;
    letter-spacing:-3px;
    color:#f5f5f7;
    font-family:Segoe UI, sans-serif;
  "
>
  Kalidash Palaniappan<span style="color:#8a8a93;font-weight:200;">.</span>
</h1>

<div
  style="
    width:40px;
    height:2px;
    background:#f5f5f7;
    opacity:0.2;
    margin-top:12px;
  "
></div>

</div>
