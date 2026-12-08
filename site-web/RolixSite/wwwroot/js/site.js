// ROLIX : cadrans à l'heure de Genève + menu mobile.
(() => {
  const reduit = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  const format = new Intl.DateTimeFormat("fr-CH", {
    timeZone: "Europe/Zurich", hour: "2-digit", minute: "2-digit", second: "2-digit", hour12: false,
  });

  function heureGeneve() {
    const parts = Object.fromEntries(format.formatToParts(new Date()).map(p => [p.type, p.value]));
    return { h: +parts.hour % 12, m: +parts.minute, s: +parts.second, texte: `${parts.hour}:${parts.minute}` };
  }

  const cadrans = [...document.querySelectorAll('svg[data-live="geneve"]')];
  const etiquettes = [...document.querySelectorAll("[data-heure-geneve]")];
  // Angles cumulés : évite que la trotteuse "recule" en passant de 59 à 0.
  let tours = { s: 0, m: 0 };
  let derniere = null;

  function poser(premiereFois) {
    const t = heureGeneve();
    if (derniere) {
      if (t.s < derniere.s) tours.s += 1;
      if (t.m < derniere.m) tours.m += 1;
    }
    derniere = t;
    const angleS = (t.s + tours.s * 60) * 6;
    const angleM = (t.m + tours.m * 60) * 6 + t.s * 0.1;
    const angleH = t.h * 30 + t.m * 0.5;

    for (const svg of cadrans) {
      svg.querySelector(".aiguille-h").style.transform = `rotate(${angleH}deg)`;
      svg.querySelector(".aiguille-m").style.transform = `rotate(${angleM}deg)`;
      svg.querySelector(".aiguille-s").style.transform = `rotate(${angleS}deg)`;
    }
    for (const el of etiquettes) el.textContent = t.texte;
  }

  if (cadrans.length || etiquettes.length) {
    // Moment unique : au chargement, les aiguilles quittent 10:10 pour se mettre à l'heure.
    if (!reduit) cadrans.forEach(c => c.classList.add("reglage"));
    requestAnimationFrame(() => requestAnimationFrame(() => poser(true)));
    setTimeout(() => cadrans.forEach(c => c.classList.remove("reglage")), 2000);
    setInterval(poser, reduit ? 30000 : 1000);
  }

  // Menu mobile
  const bouton = document.querySelector(".menu-bouton");
  const nav = document.getElementById("nav-principale");
  bouton?.addEventListener("click", () => {
    const ouvert = nav.classList.toggle("ouvert");
    bouton.setAttribute("aria-expanded", String(ouvert));
  });
})();

// Carrousel des nouveautés : les boutons font défiler d'une carte, et se désactivent aux extrémités.
(() => {
  for (const piste of document.querySelectorAll("[data-carrousel]")) {
    const section = piste.closest("section");
    const prec = section?.querySelector("[data-carrousel-precedent]");
    const suiv = section?.querySelector("[data-carrousel-suivant]");
    if (!prec || !suiv) continue;
    const pas = () => {
      const carte = piste.querySelector("li");
      const ecart = parseFloat(getComputedStyle(piste).columnGap) || 0;
      return carte ? carte.getBoundingClientRect().width + ecart : piste.clientWidth;
    };
    const maj = () => {
      prec.disabled = piste.scrollLeft <= 2;
      suiv.disabled = piste.scrollLeft + piste.clientWidth >= piste.scrollWidth - 2;
    };
    prec.addEventListener("click", () => piste.scrollBy({ left: -pas() }));
    suiv.addEventListener("click", () => piste.scrollBy({ left: pas() }));
    piste.addEventListener("scroll", maj, { passive: true });
    window.addEventListener("resize", maj);
    maj();
  }
})();
