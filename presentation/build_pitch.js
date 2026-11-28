// Genera el pitch corto (7 diapositivas): node build_pitch.js
const path = require("path");
const fs = require("fs");
const pptxgen = require("pptxgenjs");
const React = require("react");
const ReactDOMServer = require("react-dom/server");
const sharp = require("sharp");
const fa = require("react-icons/fa6");

const OUT = path.join(__dirname, "Pitch_Laboratorio_de_Mezclas.pptx");
const DOCS = path.join(__dirname, "..", "docs");
const shot = (n) => path.join(DOCS, n + ".png");

const C = { ink: "1B1530", deep: "120D24", soft: "F4F2F9", copper: "F29A3A", teal: "35C9B8", pink: "E8559A", green: "2FBF71", red: "E5484D", amber: "E6A019", muted: "8A84A3", white: "FFFFFF" };

const pres = new pptxgen();
pres.layout = "LAYOUT_WIDE"; // 13.33 x 7.5
pres.title = "Laboratorio de Mezclas – Pitch";

async function icon(Comp, color, size = 256) {
  const svg = ReactDOMServer.renderToStaticMarkup(React.createElement(Comp, { color: "#" + color, size: String(size) }));
  const buf = await sharp(Buffer.from(svg)).resize(size, size).png().toBuffer();
  return "image/png;base64," + buf.toString("base64");
}

function photo(s, name, x, y, w, h, opts = {}) {
  if (!fs.existsSync(shot(name))) return;
  s.addImage({ path: shot(name), x, y, w, h, sizing: { type: "cover", w, h }, rounding: false, ...opts });
}

function frame(s, name, x, y, w) {
  const h = w * 9 / 16;
  s.addShape(pres.ShapeType.rect, { x: x - 0.05, y: y - 0.05, w: w + 0.1, h: h + 0.1, fill: { color: C.copper }, line: { type: "none" } });
  photo(s, name, x, y, w, h);
  return h;
}

function darkSlide() {
  const s = pres.addSlide();
  s.background = { color: C.ink };
  return s;
}

function title(s, text, sub) {
  s.addText(text, { x: 0.6, y: 0.35, w: 12.1, h: 0.85, fontFace: "Arial Black", fontSize: 34, color: C.white, margin: 0 });
  s.addShape(pres.ShapeType.rect, { x: 0.6, y: 1.2, w: 1.4, h: 0.07, fill: { color: C.copper }, line: { type: "none" } });
  if (sub) s.addText(sub, { x: 0.6, y: 1.32, w: 12.1, h: 0.45, fontFace: "Calibri", fontSize: 16, color: C.muted, margin: 0 });
}

(async () => {
  const I = {
    flask: await icon(fa.FaFlask, C.ink), fire: await icon(fa.FaFire, C.ink), list: await icon(fa.FaListCheck, C.ink),
    snow: await icon(fa.FaSnowflake, C.ink), book: await icon(fa.FaBookOpen, C.ink), hand: await icon(fa.FaHandBackFist, C.ink),
    martini: await icon(fa.FaMartiniGlass, C.ink), plug: await icon(fa.FaPlug, C.ink), sliders: await icon(fa.FaSliders, C.ink),
    vr: await icon(fa.FaVrCardboard, C.ink), music: await icon(fa.FaMusic, C.ink), users: await icon(fa.FaUsers, C.ink),
    chart: await icon(fa.FaChartLine, C.ink), clock: await icon(fa.FaStopwatch, C.ink), github: await icon(fa.FaGithub, C.white),
  };
  const tile = (s, ic, x, y, size, color) => {
    s.addShape(pres.ShapeType.roundRect, { x, y, w: size, h: size, rectRadius: 0.1, fill: { color }, line: { type: "none" } });
    const p = size * 0.22;
    s.addImage({ data: ic, x: x + p, y: y + p, w: size - 2 * p, h: size - 2 * p });
  };

  // 1 · Portada -----------------------------------------------------------
  let s = pres.addSlide();
  photo(s, "screenshots/mix/02_general", 0, 0, 13.333, 7.5);
  s.addShape(pres.ShapeType.rect, { x: 0, y: 0, w: 13.333, h: 7.5, fill: { color: C.deep, transparency: 30 }, line: { type: "none" } });
  s.addShape(pres.ShapeType.rect, { x: 0.8, y: 2.35, w: 0.12, h: 2.3, fill: { color: C.copper }, line: { type: "none" } });
  s.addText("LABORATORIO\nDE MEZCLAS", { x: 1.15, y: 2.2, w: 11, h: 2.0, fontFace: "Arial Black", fontSize: 58, color: C.white, margin: 0, lineSpacingMultiple: 0.9 });
  s.addText("Un laboratorio de química detrás de la barra", { x: 1.15, y: 4.2, w: 11, h: 0.6, fontFace: "Calibri", fontSize: 26, color: C.copper, margin: 0 });
  s.addText("Realidad virtual · Meta Quest · Unity + XR Interaction Toolkit", { x: 1.15, y: 6.5, w: 11, h: 0.4, fontFace: "Calibri", fontSize: 15, color: "D9D4EA", margin: 0 });
  s.addNotes("Laboratorio de Mezclas: un laboratorio de química en realidad virtual, ambientado en un bar.");

  // 2 · La idea -----------------------------------------------------------
  s = darkSlide();
  title(s, "La idea", "Opción 3 del enunciado: Laboratorio Científico XR");
  frame(s, "pc_demo/03_pedido", 0.6, 1.95, 7.2);
  const idea = [
    ["El cliente pide una bebida", "esa es la fórmula a lograr"],
    ["Cada ingrediente es una sustancia", "ácido, gas, alcohol, picante, lácteo, cafeína, frío"],
    ["La mezcla reacciona en el cliente", "si aciertas suma puntos; si no, ves la reacción"],
  ];
  idea.forEach(([t, d], i) => {
    const y = 2.0 + i * 1.45;
    s.addText(String(i + 1), { x: 8.3, y, w: 0.6, h: 0.6, fontFace: "Arial Black", fontSize: 28, color: C.copper, margin: 0 });
    s.addText(t, { x: 9.0, y, w: 3.9, h: 0.75, fontFace: "Calibri", fontSize: 19, bold: true, color: C.white, margin: 0, valign: "top" });
    s.addText(d, { x: 9.0, y: y + 0.72, w: 3.9, h: 0.6, fontFace: "Calibri", fontSize: 14, color: "C9C3DD", margin: 0, valign: "top" });
  });
  s.addNotes("En vez de tubos de ensayo, ingredientes con propiedades. El cliente es el tubo de ensayo: muestra el resultado de cada mezcla.");

  // 3 · Cómo se juega -----------------------------------------------------
  s = darkSlide();
  title(s, "Cómo se juega", "Un turno de 4 minutos: preparar lo que pide cada cliente antes de que pierda la paciencia");
  const steps = [[I.martini, "Mezclar", "hasta 4 ingredientes"], [I.sliders, "Ajustar", "temperatura y agitar"], [I.list, "Analizar", "estable · inestable · tóxica"], [I.hand, "Servir", "y ver la reacción"]];
  steps.forEach(([ic, t, d], i) => {
    const x = 0.6 + i * 1.75;
    tile(s, ic, x + 0.3, 2.1, 0.95, i % 2 ? C.teal : C.copper);
    s.addText(t, { x, y: 3.15, w: 1.55, h: 0.45, fontFace: "Calibri", fontSize: 18, bold: true, color: C.white, align: "center", margin: 0 });
    s.addText(d, { x, y: 3.6, w: 1.55, h: 0.7, fontFace: "Calibri", fontSize: 12, color: "C9C3DD", align: "center", margin: 0, valign: "top" });
  });
  s.addShape(pres.ShapeType.roundRect, { x: 0.6, y: 4.65, w: 6.85, h: 2.2, rectRadius: 0.08, fill: { color: "2A2245" }, line: { type: "none" } });
  s.addText([
    { text: "Entrenamiento guiado al inicio", options: { bullet: true, breakLine: true } },
    { text: "Eventos inesperados: hora pico y apagón", options: { bullet: true, breakLine: true } },
    { text: "3 desmayos y se acaba el turno", options: { bullet: true, breakLine: true } },
    { text: "Puntaje, récord e historial guardados", options: { bullet: true } },
  ], { x: 0.85, y: 4.75, w: 6.4, h: 2.0, fontFace: "Calibri", fontSize: 15, color: C.white, paraSpaceAfter: 4, valign: "middle" });
  frame(s, "screenshots/mix/05_estacion", 7.85, 2.05, 4.9);
  s.addText("La estación: temperatura · vaso · analizador · agitar", { x: 7.85, y: 4.95, w: 4.9, h: 0.35, fontFace: "Calibri", fontSize: 12, italic: true, color: C.muted, margin: 0 });
  s.addNotes("El ciclo es mezclar, ajustar, analizar y servir. Hay entrenamiento, temporizador, eventos inesperados, fallo y puntaje.");

  // 4 · La química (las 5 funciones) -------------------------------------
  s = darkSlide();
  title(s, "La química del juego", "Las cinco funciones que pide la opción 3 son mecánicas reales");
  const f5 = [[I.flask, "Combinar", "19 ingredientes"], [I.fire, "Reaccionar", "17 reacciones"], [I.list, "Clasificar", "analizador químico"], [I.snow, "Estabilizar", "el frío la neutraliza"], [I.book, "Descubrir", "38 fórmulas y un libro"]];
  f5.forEach(([ic, t, d], i) => {
    const x = 0.6 + i * 2.48;
    s.addShape(pres.ShapeType.roundRect, { x, y: 1.95, w: 2.3, h: 2.05, rectRadius: 0.1, fill: { color: "2A2245" }, line: { type: "none" } });
    tile(s, ic, x + 0.75, 2.15, 0.8, i % 2 ? C.teal : C.copper);
    s.addText(t, { x, y: 3.05, w: 2.3, h: 0.45, fontFace: "Calibri", fontSize: 19, bold: true, color: C.white, align: "center", margin: 0 });
    s.addText(d, { x, y: 3.48, w: 2.3, h: 0.4, fontFace: "Calibri", fontSize: 13, color: "C9C3DD", align: "center", margin: 0 });
  });
  [["screenshots/mix/reaccion_Llamarada", "Llamarada: alcohol + calor"], ["pc_demo/06_reaccion_Nausea", "Náusea: leche + limón"], ["pc_demo/14_reaccion_Explosion", "Explosión: gas + efervescente"]].forEach(([n, cap], i) => {
    const x = 0.6 + i * 4.15;
    frame(s, n, x, 4.35, 3.85);
    s.addText(cap, { x, y: 6.6, w: 3.85, h: 0.35, fontFace: "Calibri", fontSize: 12, italic: true, color: C.muted, margin: 0 });
  });
  s.addNotes("Combinar, activar reacciones, clasificar, estabilizar y descubrir fórmulas. Cada una tiene una mecánica concreta.");

  // 5 · En VR, con las manos ---------------------------------------------
  s = darkSlide();
  title(s, "En realidad virtual, con las manos", "Meta Quest · XR Interaction Toolkit");
  photo(s, "screenshots/mix/04_estante_derecho", 6.9, 1.95, 5.85, 4.9);
  s.addShape(pres.ShapeType.rect, { x: 6.85, y: 1.9, w: 0.06, h: 5.0, fill: { color: C.copper }, line: { type: "none" } });
  const vr = [[I.hand, "Agarrar", "botellas y vaso con el botón lateral"], [I.martini, "Verter", "inclinando la botella sobre el vaso"], [I.sliders, "Palancas", "temperatura y agitar, con la mano"], [I.plug, "Servir", "soltar el vaso en el posavasos (socket)"], [I.vr, "Moverse", "caminar, girar y teletransporte"]];
  vr.forEach(([ic, t, d], i) => {
    const y = 1.95 + i * 0.98;
    tile(s, ic, 0.6, y, 0.72, i % 2 ? C.teal : C.copper);
    s.addText(t, { x: 1.5, y: y - 0.02, w: 5, h: 0.4, fontFace: "Calibri", fontSize: 18, bold: true, color: C.white, margin: 0 });
    s.addText(d, { x: 1.5, y: y + 0.36, w: 5.2, h: 0.4, fontFace: "Calibri", fontSize: 14, color: "C9C3DD", margin: 0 });
  });
  s.addNotes("Se juega con las manos: agarrar, inclinar para verter, sacudir para agitar, soltar en el posavasos para servir. También funciona en PC.");

  // 6 · Lo que lo hace especial ------------------------------------------
  s = darkSlide();
  title(s, "Lo que lo hace especial");
  const sp = [
    [I.fire, "Reacciones exageradas", "el cliente vomita, se prende, explota o se desmaya", "screenshots/mix/reaccion_Desmayo"],
    [I.users, "Clientes distintos", "9 personajes con su nombre, ropa y peinado", "screenshots/mix/reaccion_Perfecto"],
    [I.music, "Un bar vivo", "pista de baile, DJ, luces al ritmo y rockola", "screenshots/mix/06_pista"],
    [I.chart, "Progreso guardado", "récord, libro de reacciones e historial", "screenshots/mix/13_historial"],
  ];
  sp.forEach(([ic, t, d, img], i) => {
    const x = 0.6 + i * 3.1;
    frame(s, img, x, 1.7, 2.9);
    tile(s, ic, x, 3.55, 0.6, i % 2 ? C.teal : C.copper);
    s.addText(t, { x: x + 0.72, y: 3.55, w: 2.2, h: 0.6, fontFace: "Calibri", fontSize: 16, bold: true, color: C.white, margin: 0, valign: "middle" });
    s.addText(d, { x, y: 4.3, w: 2.9, h: 0.9, fontFace: "Calibri", fontSize: 13, color: "C9C3DD", margin: 0, valign: "top" });
  });
  s.addShape(pres.ShapeType.roundRect, { x: 0.6, y: 5.55, w: 12.1, h: 1.3, rectRadius: 0.08, fill: { color: "2A2245" }, line: { type: "none" } });
  s.addText("Una sola lógica para VR y PC · datos editables sin código · 19 pruebas automáticas", { x: 0.9, y: 5.55, w: 11.5, h: 1.3, fontFace: "Calibri", fontSize: 18, color: C.copper, bold: true, valign: "middle", align: "center" });
  s.addNotes("Lo que lo diferencia: reacciones visibles, clientes distintos, ambiente de discoteca y progreso guardado. Por dentro, una sola lógica para VR y PC, probada.");

  // 7 · Cierre ------------------------------------------------------------
  s = pres.addSlide();
  photo(s, "screenshots/mix/09_desde_pista", 0, 0, 13.333, 7.5);
  s.addShape(pres.ShapeType.rect, { x: 0, y: 0, w: 13.333, h: 7.5, fill: { color: C.deep, transparency: 30 }, line: { type: "none" } });
  s.addText("Mezcla, analiza, estabiliza…\ny mira qué pasa.", { x: 0.8, y: 2.1, w: 11.7, h: 2.0, fontFace: "Arial Black", fontSize: 44, color: C.white, margin: 0 });
  s.addText("Demo en vivo", { x: 0.8, y: 4.3, w: 11.7, h: 0.6, fontFace: "Calibri", fontSize: 26, color: C.copper, margin: 0 });
  s.addImage({ data: I.github, x: 0.8, y: 6.35, w: 0.45, h: 0.45 });
  s.addText("github.com/Juanortizd17/Proyecto_Final_VR_2026", { x: 1.4, y: 6.35, w: 10, h: 0.45, fontFace: "Calibri", fontSize: 15, color: "D9D4EA", margin: 0, valign: "middle" });
  s.addNotes("Cierre y paso a la demo en vivo.");

  await pres.writeFile({ fileName: OUT });
  console.log("OK " + OUT);
})().catch((e) => { console.error(e); process.exit(1); });
