window.dockviewInterop = (function () {
    let api = null;
    let dataGroup = null;
    let bottomGroup = null;
    let dotNetRef = null;

    // --- 1. מחלקת הפאנל (עם סרגל כלים ולוגיקת חיפוש) ---
    class Panel {
        constructor() {
            this._element = document.createElement('div');
            this._element.className = 'panel-wrapper';
            // סגנונות בסיס לפאנל כדי שיתפוס את כל הגובה
            this._element.style.height = '100%';
            this._element.style.display = 'flex';
            this._element.style.flexDirection = 'column';
            this._element.style.overflow = 'hidden';
        }

        get element() { return this._element; }

        init(parameters) {
            const panelId = parameters.params?.id || 'unknown';
            const title = parameters.params?.title || 'Title';
            const content = parameters.params?.content || '';

            // יצירת סרגל כלים פנימי (HTML נקי)
            const toolbar = document.createElement('div');
            toolbar.className = 'dock-internal-toolbar'; // Class for Global CSS

            // כפתור פופאפ
            const btnPopup = document.createElement('button');
            btnPopup.innerHTML = '⚙ פעולות';
            btnPopup.className = 'dock-internal-btn';
            btnPopup.onclick = () => {
                if (dotNetRef) {
                    dotNetRef.invokeMethodAsync('OpenPanelPopup', panelId);
                }
            };

            // שדה חיפוש
            const searchContainer = document.createElement('div');
            searchContainer.className = 'dock-search-container';

            const searchInput = document.createElement('input');
            searchInput.type = 'text';
            searchInput.placeholder = 'חפש ב' + title + '...';
            searchInput.className = 'dock-internal-input';

            // >>> חידוש 1: האזנה לאירוע הקלדה (Search) <<<
            searchInput.oninput = (e) => {
                if (dotNetRef) {
                    // קריאה ל-C# לביצוע הסינון (Debounce מומלץ לממש ב-C# אם העומס גדול)
                    dotNetRef.invokeMethodAsync('SearchPanel', panelId, e.target.value);
                }
            };

            searchContainer.appendChild(searchInput);

            // הוספה לסרגל
            toolbar.appendChild(btnPopup);
            toolbar.appendChild(searchContainer);

            // יצירת אזור התוכן
            const contentDiv = document.createElement('div');
            // >>> חידוש 2: ID ייחודי לתוכן כדי שנוכל להחליף אותו <<<
            contentDiv.id = `panel-content-${panelId}`;
            contentDiv.className = 'dock-internal-content';
            contentDiv.innerHTML = content;

            // הרכבת הפאנל
            this._element.appendChild(toolbar);
            this._element.appendChild(contentDiv);
        }

        update(event) {
            // לוגיקה לעדכון אם צריך
        }

        dispose() {
            // ניקוי אם צריך
        }
    }

    class Watermark {
        constructor() {
            this._element = document.createElement('div');
            this._element.className = 'watermark-container';
        }
        get element() { return this._element; }
        init() {
            this._element.innerHTML = `
                <div class="watermark-content">
                    <h2>ברוכים הבאים למערכת</h2>
                    <p>בחר אפשרות מהתפריט כדי להתחיל</p>
                </div>
            `;
        }
        dispose() { }
    }

    // --- פונקציות עזר לקבוצות ---
    function ensureDataGroup() {
        if (!dataGroup || !api.groups.includes(dataGroup)) {
            dataGroup = api.addGroup();
        }
        return dataGroup;
    }

    function ensureBottomGroup() {
        if (!bottomGroup || !api.groups.includes(bottomGroup)) {
            const mainGroup = ensureDataGroup();
            bottomGroup = api.addGroup({
                referenceGroup: mainGroup,
                direction: 'below'
            });
            // נותן גובה יחסי
            setTimeout(() => {
                if (dataGroup && bottomGroup && api.element) {
                    const totalHeight = api.element.clientHeight;
                    if (totalHeight > 0) {
                        dataGroup.api.setSize({ size: Math.floor(totalHeight * 0.7) });
                    }
                }
            }, 100);
        }
        return bottomGroup;
    }

    return {
        initDockview: function (container, dotNetReference) {
            dotNetRef = dotNetReference;
            const dockviewCore = window['dockview-core'];

            if (!dockviewCore) {
                console.error("Dockview core not loaded!");
                return;
            }

            const { createDockview, themeLightSpaced } = dockviewCore;

            // יצירת המופע הראשי
            api = createDockview(container, {
                theme: themeLightSpaced,
                createComponent: () => new Panel(),
                createWatermarkComponent: () => new Watermark()
            });

            dataGroup = api.addGroup();
        },

        addPanel: function (id, title, content, icon, isBottomPanel, isDataPanel) {
            if (!api) return false;

            const existingPanel = api.getPanel(id);
            if (existingPanel) {
                this.showPanel(id);
                return false;
            }

            let targetGroup;
            if (isBottomPanel) targetGroup = ensureBottomGroup();
            else targetGroup = ensureDataGroup();

            api.addPanel({
                id: id,
                title: `${icon} ${title}`,
                component: 'default',
                params: { id, title, content },
                position: { referenceGroup: targetGroup }
            });

            return true;
        },

        showPanel: function (id) {
            if (!api) return false;
            const panel = api.getPanel(id);
            if (panel) {
                panel.api.setActive();
                return true;
            }
            return false;
        },

        closePanel: function (id) {
            if (api) {
                const panel = api.getPanel(id);
                if (panel) panel.api.close();
            }
        },

        panelExists: function (id) {
            return api && api.getPanel(id) !== undefined;
        },

        // >>> חידוש 3: פונקציה לעדכון HTML של פאנל קיים (עבור חיפוש) <<<
        updatePanelContent: function (id, newContent) {
            const contentDiv = document.getElementById(`panel-content-${id}`);
            if (contentDiv) {
                contentDiv.innerHTML = newContent;
            }
        },

        // >>> חידוש 4: גישור ללחיצה על שורה בטבלה <<<
        handleRowClick: function (panelId, rowId) {
            if (dotNetRef) {
                dotNetRef.invokeMethodAsync('HandleRowClick', panelId, rowId);
            }
        }
    };
})();

// >>> חידוש 5: פונקציה גלובלית שה-HTML שנוצר ב-C# יכול לקרוא לה <<<
window.onTablePopupClick = (panelId, itemId) => {
    // מעביר את הקריאה לאובייקט הפנימי המנוהל
    window.dockviewInterop.handleRowClick(panelId, itemId.toString());
};