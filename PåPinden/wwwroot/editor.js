window.editor = {
    bold: function () {
        document.execCommand('bold');
    },
    italic: function () {
        document.execCommand('italic');
    },
    underline: function () {
        document.execCommand('underline');
    },
    color: function (value) {
        document.execCommand('foreColor', false, value);
    },
    getHtml: (el) => el.innerHTML,
    setHtml: (el, html) => { el.innerHTML = html; }
};