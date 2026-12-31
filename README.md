# Tropical Monkey Adventure (Unity 2.5D + Android + Blender)

Juego de plataformas 2.5D estilo **Donkey Kong Country: Tropical Freeze** para Android (16:9), con:
- **Nivel 1-1: Costa Palmera** construible automáticamente en **1 clic** dentro de Unity.
- Controlador de mono 2.5D (`MonkeyController.cs`) con aceleración suave, *Coyote Time*, salto variable, voltereta (Botón B), **Barriles Cañón**, **Lianas**, **Bananas** y **Cangrejo Ermitaño**.
- **HUD táctil móvil 16:9** (D-Pad deslizable + Botones A/B + Bananas + Corazones + Puntaje + Pausa).
- **Script automático de Blender** para generar los primeros modelos 3D `.fbx`.

---

## Paso 1: Verificar si tienes Unity Hub o Unity instalado

### En Windows:
1. Presiona la tecla **Windows** y escribe `Unity`.
2. Si aparece **Unity Hub** → ábrelo.
3. Si solo aparece **Unity 2022.3...** o **Unity 6000...** (sin Unity Hub), igual puedes abrir el proyecto, pero te recomiendo descargar gratis **Unity Hub** desde [unity.com/download](https://unity.com/download) porque facilita abrir proyectos y exportar a Android.

### En Mac:
1. Abre **Spotlight** (`Cmd + Espacio`) y escribe `Unity`.
2. Revisa si aparece **Unity Hub** en `/Applications`.

---

## Paso 2: Descargar y Abrir el Proyecto en Unity

1. En esta página de GitHub, haz clic en el botón verde **`<> Code`** → **`Download ZIP`**.
2. Descomprime el archivo `.zip` en tu PC (por ejemplo en `Documentos/tropical-monkey-unity`).
3. Abre **Unity Hub** → haz clic en **`Add`** (o **`Open`**) → selecciona la carpeta `tropical-monkey-unity`.
4. Haz clic sobre el proyecto en Unity Hub para abrirlo (la primera vez tardará 1–2 minutos mientras Unity importa todo).

---

## Paso 3: Construir el Nivel 1-1 en 1 Solo Clic

Cuando Unity termine de abrir:
1. Mira la barra superior de menús (al lado de *File, Edit, Assets...*).
2. Verás un menú nuevo llamado **`Tropical Monkey`**.
3. Haz clic en:
   **`Tropical Monkey` → `1. Construir Nivel 1-1 (Costa Palmera)`**
4. ¡Listo! Unity creará automáticamente:
   - Todo el escenario de **Costa Palmera** (muelles, puente colgante, Barriles Cañón, arco de 7 Bananas, Liana colgante, Cangrejo Ermitaño, palmeras, océano y volcán lejano).
   - El **Mono protagonista** con pañuelo rojo.
   - La cámara 2.5D con FOV 30° y luces tropicales.
   - El **HUD táctil 16:9** conectado y listo para tocar.
5. Presiona el botón **Play (▶)** arriba al centro para jugar de inmediato:
   - **Flechas / A-D** (o **D-Pad** con el mouse): Moverse.
   - **Espacio** (o **Botón A**): Saltar / Disparar Barril / Soltar Liana.
   - **Shift** (o **Botón B**): Voltereta para derrotar enemigos.

---

## Paso 4: Generar los Modelos 3D en Blender (Opcional ahora)

1. Abre **Blender** → ve a la pestaña **`Scripting`** arriba.
2. Haz clic en **`Open`** y abre `ArtSource/BlenderScripts/generate_tropical_assets.py`.
3. Haz clic en **Play (▶ Run Script)**.
4. Se exportarán automáticamente a `Assets/_Project/Art/Models/`:
   - `Props/PROP_BarrelCannon.fbx`
   - `Props/PROP_Banana.fbx`
   - `Environment/ENV_WoodPlatform_2m.fbx`

---

## Paso 5: Exportar `.apk` para tu Celular Android

1. En Unity, haz clic en **`Tropical Monkey` → `2. Configurar Ajustes Android (16:9 Horizontal)`**.
2. Ve a **`File` → `Build Profiles`** (o **`Build Settings`** en Unity 2022).
3. Selecciona **`Android`** y haz clic en **`Switch Platform`**.
4. Haz clic en **`Build`** y guarda tu archivo `TropicalMonkey.apk` para instalarlo en tu teléfono.
