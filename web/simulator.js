window.MouseOrbSim = {
  activeWorkspace: "dev",
  activeWorkflow: "dev",
  pinnedNode: null,
  latestTag: "v1.0.0",
  workspaces: {
    dev: {
      name: "Workspace", nameAr: "مساحة العمل", sub: "8 Actions", subAr: "8 إجراءات",
      nodes: [
        { en: "Format Code", ar: "تنسيق الكود", key: "Shift+Alt+F" },
        { en: "Terminal", ar: "الطرفية", key: "Ctrl+`" },
        { en: "Save All", ar: "حفظ الكل", key: "Ctrl+S" },
        { en: "Copy", ar: "نسخ", key: "Ctrl+C" },
        { en: "Paste", ar: "لصق", key: "Ctrl+V" },
        { en: "Undo", ar: "تراجع", key: "Ctrl+Z" },
        { en: "Task Mgr", ar: "مدير المهام", key: "Ctrl+Shift+Esc" },
        { en: "Snip Region", ar: "لقطة شاشة", key: "Win+Shift+S" }
      ]
    },
    design: {
      name: "Design Studio", nameAr: "استوديو التصميم", sub: "8 Actions", subAr: "8 إجراءات",
      nodes: [
        { en: "Color Pick", ar: "التقاط لون", key: "Win+Shift+C" },
        { en: "Duplicate", ar: "تكرار", key: "Ctrl+D" },
        { en: "Group Layers", ar: "تجميع", key: "Ctrl+G" },
        { en: "Zoom 100%", ar: "تكبير 100%", key: "Shift+0" },
        { en: "Copy", ar: "نسخ", key: "Ctrl+C" },
        { en: "Paste", ar: "لصق", key: "Ctrl+V" },
        { en: "Snip Region", ar: "لقطة شاشة", key: "Win+Shift+S" },
        { en: "Undo", ar: "تراجع", key: "Ctrl+Z" }
      ]
    },
    media: {
      name: "Media Hub", nameAr: "الوسائط", sub: "8 Actions", subAr: "8 إجراءات",
      nodes: [
        { en: "Play / Pause", ar: "تشغيل / إيقاف", key: "Media" },
        { en: "Next Track", ar: "المقطع التالي", key: "Media Next" },
        { en: "Vol Up", ar: "رفع الصوت", key: "Vol +" },
        { en: "Mute Audio", ar: "كتم الصوت", key: "Mute" },
        { en: "Vol Down", ar: "خفض الصوت", key: "Vol -" },
        { en: "Prev Track", ar: "السابق", key: "Media Prev" },
        { en: "Clipboard", ar: "الحافظة", key: "Win+V" },
        { en: "Task Mgr", ar: "مدير المهام", key: "Ctrl+Shift+Esc" }
      ]
    },
    browser: {
      name: "Web Fleet", nameAr: "المتصفح", sub: "8 Actions", subAr: "8 إجراءات",
      nodes: [
        { en: "New Tab", ar: "تبويب جديد", key: "Ctrl+T" },
        { en: "Close Tab", ar: "إغلاق تبويب", key: "Ctrl+W" },
        { en: "Reopen Tab", ar: "إعادة فتح", key: "Ctrl+Shift+T" },
        { en: "Find in Page", ar: "بحث في الصفحة", key: "Ctrl+F" },
        { en: "Refresh", ar: "تحديث", key: "F5" },
        { en: "Back", ar: "للخلف", key: "Alt+Left" },
        { en: "Forward", ar: "للأمام", key: "Alt+Right" },
        { en: "Clipboard", ar: "الحافظة", key: "Win+V" }
      ]
    }
  },
  workflows: {
    dev: {
      en: { badge: "Auto-Switched on code.exe", title: "Ship Faster Inside VS Code & Terminals", desc: "Format code, toggle terminals, chain Git macros, and launch Task Manager without leaving your mouse hand.",
        keys: [{ label: "Format Code", key: "Shift+Alt+F" }, { label: "Toggle Terminal", key: "Ctrl+`" }, { label: "Save All", key: "Ctrl+S" }, { label: "Git Build Macro", key: "Macro Studio" }] },
      ar: { badge: "تبديل تلقائي عند code.exe", title: "برمجة أسرع داخل VS Code والطرفية", desc: "نسّق الكود وافتح الطرفية ونفّذ أوامر Git ومدير المهام مباشرة بدون ترك الفأرة.",
        keys: [{ label: "تنسيق الكود", key: "Shift+Alt+F" }, { label: "فتح الطرفية", key: "Ctrl+`" }, { label: "حفظ الكل", key: "Ctrl+S" }, { label: "ماكرو البناء", key: "Macro Studio" }] }
    },
    design: {
      en: { badge: "Auto-Switched on figma.exe", title: "Zero Menu Hunting in Figma & Photoshop", desc: "Sample screen colors, duplicate frames, group layers, and snap to 100% zoom with zero menu hunting.",
        keys: [{ label: "Color Picker", key: "Win+Shift+C" }, { label: "Duplicate", key: "Ctrl+D" }, { label: "Group Layers", key: "Ctrl+G" }, { label: "Zoom 100%", key: "Shift+0" }] },
      ar: { badge: "تبديل تلقائي عند figma.exe", title: "صمّم بانسيابية داخل Figma وPhotoshop", desc: "التقط الألوان وكرّر العناصر واجمع الطبقات واضبط التكبير 100% بدون البحث في القوائم.",
        keys: [{ label: "التقاط لون", key: "Win+Shift+C" }, { label: "تكرار العنصر", key: "Ctrl+D" }, { label: "تجميع الطبقات", key: "Ctrl+G" }, { label: "تكبير 100%", key: "Shift+0" }] }
    },
    power: {
      en: { badge: "Works Globally Across Windows", title: "One Wheel for Media, Tabs & Windows", desc: "Control media playback, instant mute, browser tabs, and window switching from any monitor.",
        keys: [{ label: "Play / Pause", key: "Media" }, { label: "Reopen Tab", key: "Ctrl+Shift+T" }, { label: "Clipboard", key: "Win+V" }, { label: "Region Snip", key: "Win+Shift+S" }] },
      ar: { badge: "يعمل في كل نظام ويندوز", title: "تحكم كامل بالوسائط والتبويبات والنوافذ", desc: "تحكم بالوسائط وكتم الصوت وتبويبات المتصفح وتبديل النوافذ من أي شاشة.",
        keys: [{ label: "تشغيل / إيقاف", key: "Media" }, { label: "إعادة فتح تبويب", key: "Ctrl+Shift+T" }, { label: "سجل الحافظة", key: "Win+V" }, { label: "لقطة شاشة", key: "Win+Shift+S" }] }
    }
  },
  cycleWorkspace(dir) {
    const keys = Object.keys(this.workspaces);
    const idx = keys.indexOf(this.activeWorkspace);
    const next = keys[(idx + dir + keys.length) % keys.length];
    this.pinnedNode = null;
    this.setWorkspace(next);
  },
  setWorkspace(key) {
    this.activeWorkspace = key;
    document.querySelectorAll("[data-ws-btn]").forEach((b) => b.classList.toggle("active", b.getAttribute("data-ws-btn") === key));
    this.renderOrb();
  },
  setWorkflow(key) {
    this.activeWorkflow = key;
    document.querySelectorAll("[data-wf-btn]").forEach((b) => b.classList.toggle("active", b.getAttribute("data-wf-btn") === key));
    this.renderWorkflow();
  },
  focusNode(idx, fromClick = false) {
    if (fromClick) {
      if (this.pinnedNode === idx) {
        this.pinnedNode = null;
        this.renderOrb();
        return;
      }
      this.pinnedNode = idx;
    }
    const ws = this.workspaces[this.activeWorkspace];
    const node = ws.nodes[idx];
    const isAr = window.MouseOrbI18n && window.MouseOrbI18n.isArabic;
    document.querySelectorAll(".radial-satellite").forEach((el, i) => el.classList.toggle("active", i === idx));
    const titleEl = document.getElementById("hubTitle");
    const subEl = document.getElementById("hubSub");
    const promptEl = document.getElementById("activeNodeText");
    if (titleEl) titleEl.textContent = isAr ? node.ar : node.en;
    if (subEl) subEl.textContent = node.key;
    if (promptEl) promptEl.textContent = `${isAr ? node.ar : node.en} — ${node.key}`;
  },
  blurNode() {
    if (this.pinnedNode !== null) {
      this.focusNode(this.pinnedNode, false);
      return;
    }
    this.renderOrb();
  },
  clearPin() {
    this.pinnedNode = null;
    this.renderOrb();
  },
  renderOrb() {
    const ws = this.workspaces[this.activeWorkspace];
    const isAr = window.MouseOrbI18n && window.MouseOrbI18n.isArabic;
    const titleEl = document.getElementById("hubTitle");
    const subEl = document.getElementById("hubSub");
    if (titleEl) titleEl.textContent = isAr ? ws.nameAr : ws.name;
    if (subEl) subEl.textContent = isAr ? ws.subAr : ws.sub;
    document.querySelectorAll(".radial-satellite").forEach((el, i) => {
      el.classList.remove("active");
      const n = ws.nodes[i];
      if (n) el.setAttribute("title", `${isAr ? n.ar : n.en} (${n.key})`);
    });
    const promptEl = document.getElementById("activeNodeText");
    if (promptEl && window.MouseOrbI18n) promptEl.textContent = window.MouseOrbI18n.strings[isAr ? "ar" : "en"].simPrompt;
  },
  renderWorkflow() {
    const isAr = window.MouseOrbI18n && window.MouseOrbI18n.isArabic;
    const data = this.workflows[this.activeWorkflow][isAr ? "ar" : "en"];
    const b = document.getElementById("wfBadge");
    const t = document.getElementById("wfTitle");
    const d = document.getElementById("wfDesc");
    const k = document.getElementById("wfKeycaps");
    if (b) b.textContent = data.badge;
    if (t) t.textContent = data.title;
    if (d) d.textContent = data.desc;
    if (k) {
      k.innerHTML = data.keys.map((item) => `<div class="p-3 rounded-xl bg-[#070B14]/75 border border-white/[0.07] flex items-center justify-between gap-2"><span class="text-xs font-semibold text-slate-200 truncate">${item.label}</span><span class="text-[11px] font-mono text-cyan-300 bg-cyan-500/10 border border-cyan-500/25 px-2 py-0.5 rounded-md flex-shrink-0">${item.key}</span></div>`).join("");
    }
  },
  renderAll() { this.renderOrb(); this.renderWorkflow(); },
  async resolveLatestRelease() {
    const applyRelease = (data) => {
      const tag = data.tag_name || "v1.0.0";
      this.latestTag = tag;
      const assets = Array.isArray(data.assets) ? data.assets : [];
      const selfZip = assets.find((a) => a.name === "MouseOrb-win-x64.zip") || assets.find((a) => (a.name || "").endsWith(".zip") && !a.name.includes("framework"));
      const liteZip = assets.find((a) => a.name === "MouseOrb-win-x64-framework-dependent.zip");
      const sha = assets.find((a) => a.name === "SHA256SUMS.txt");

      const heroBtn = document.getElementById("downloadMainBtn");
      const selfBtn = document.getElementById("dlSelfBtn");
      const liteBtn = document.getElementById("dlLiteBtn");
      const shaLink = document.getElementById("dlShaLink");
      const sizeEl = document.getElementById("downloadFileSize");
      const verBadge = document.getElementById("latestVersionBadge");

      if (verBadge) verBadge.textContent = tag;
      if (selfZip && selfZip.browser_download_url) {
        if (heroBtn) { heroBtn.href = selfZip.browser_download_url; heroBtn.removeAttribute("target"); }
        if (selfBtn) { selfBtn.href = selfZip.browser_download_url; selfBtn.removeAttribute("target"); }
        if (sizeEl && selfZip.size) sizeEl.textContent = `${tag} • ${(selfZip.size / (1024 * 1024)).toFixed(1)} MB ZIP`;
        const selfSize = document.getElementById("dlSelfSize");
        if (selfSize && selfZip.size) selfSize.textContent = `${tag} • ${(selfZip.size / (1024 * 1024)).toFixed(1)} MB`;
      }
      if (liteZip && liteZip.browser_download_url && liteBtn) {
        liteBtn.href = liteZip.browser_download_url;
        liteBtn.removeAttribute("target");
        const liteSize = document.getElementById("dlLiteSize");
        if (liteSize && liteZip.size) liteSize.textContent = `${tag} • ${Math.round(liteZip.size / 1024)} KB`;
      }
      if (sha && sha.browser_download_url && shaLink) shaLink.href = sha.browser_download_url;
    };
    try {
      const headers = { Accept: "application/vnd.github+json" };
      let res = await fetch("https://api.github.com/repos/Youssseef/MouseOrb/releases/latest", { headers });
      if (res.status === 404) {
        res = await fetch("https://api.github.com/repos/Youssseef/MouseOrb/releases?per_page=1", { headers });
        if (res.ok) { const arr = await res.json(); if (Array.isArray(arr) && arr.length > 0) applyRelease(arr[0]); }
        return;
      }
      if (res.ok) applyRelease(await res.json());
    } catch (_) {}
  }
};
document.addEventListener("DOMContentLoaded", () => {
  window.MouseOrbSim.renderAll();
  window.MouseOrbSim.resolveLatestRelease();
  if (new URLSearchParams(window.location.search).get("lang") === "ar" && window.MouseOrbI18n) window.MouseOrbI18n.apply("ar");
});
