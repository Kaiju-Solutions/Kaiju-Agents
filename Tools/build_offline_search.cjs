const fs = require("node:fs");
const path = require("node:path");

const siteRoot = path.resolve(process.argv[2]);
const styles = path.join(siteRoot, "styles");
// Use the same Lunr version and search fields as the generated browser runtime.
const lunr = require(path.join(styles, "lunr.min.js"));
const documents = JSON.parse(fs.readFileSync(path.join(siteRoot, "index.json"), "utf8").replace(/^\uFEFF/, ""));

lunr.tokenizer.separator = /[\s\-\.\(\)]+/;
const index = lunr(function () {
    this.ref("href");
    this.field("title", { boost: 50 });
    this.field("keywords", { boost: 20 });
    for (const document of Object.values(documents)) {
        this.add(document);
    }
});

fs.writeFileSync(path.join(styles, "offline-search.js"), `window.kaijuOfflineSearch = ${JSON.stringify({ documents, index })};\n`);
