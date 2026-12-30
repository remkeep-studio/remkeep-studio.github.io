Open <kbd>Tools</kbd> → <kbd>Options...</kbd>. The pages are in a tree on the left, and the search box above it finds a page by its name or by a setting on it (try *timeout* or *separator*). Settings that need it have a short description under them, and **Reset to Defaults** at the bottom of a page puts that page's settings back to their first-run values.

![Tools, Options: the Environment, General page](images/settings.png)

| Page | Settings |
|---|---|
| Environment → General | **Color theme**: Light, Dark, or follow the system. **At startup**: show the Start Window or an empty environment. The Start Window's **Show this page at startup** check box sets the same option. |
| Environment → Categories | Connection categories (see [Categories](#categories)). |
| Environment → Fonts | Fonts for Server Explorer and the Text Editor (see [Fonts](#fonts)). |
| Environment → Output | **Max lines** the Output window keeps; the oldest go first. |
| Environment → Product Updates | Whether to check for a new version when the app starts (see [Product updates](#product-updates)). |
| Server Explorer → General | **Database name prefix**: databases are shown as the prefix and their number, such as `db0`. |
| Keys → General | **Keys per SCAN call**: how many keys (or set, hash and sorted set items) each SCAN asks the server for. **Keys per batch when deleting**: how many DEL commands Delete Keys sends at once. **Close the dialog when it finishes**: Delete Keys, Set TTL and Copy Database close as soon as they're done. |
| Connection → Defaults | What new connections start with (see [Defaults for new connections](#defaults-for-new-connections)). |
| Tools → Monitor | **Refresh interval** of the Monitor tab, in seconds. It applies to Monitor tabs opened afterwards. |

## Themes

Switch quickly from <kbd>Tools</kbd> → <kbd>Theme</kbd>: **Light**, **Dark**, or **Use system settings** to follow the system's light or dark mode. The whole app changes, including the console and editors.

## Toolbars

Each toolbar has a grip (the thin strip along its left edge) and a **...** button on its right.

- Drag a toolbar by its grip to put it before or after another one.
- Click **...** → **Add or Remove Buttons** to pick the buttons it shows. The list stays open, so you can change several at once. **Reset Toolbar** brings back all its buttons.
- Right-click the toolbar area, or open <kbd>View</kbd> → <kbd>Toolbars</kbd>, to hide or show whole toolbars.
- **Customize...** (in both menus) lists every toolbar and its buttons in one dialog.

Remkeep Studio remembers your toolbars the next time it starts.

## Window layout

Server Explorer and the Output panel (Output and the Consoles, in tabs) are tool panels. Each docks on a side of the main window:

- **Server Explorer** docks on the left (the default) or the right of the main window.
- **Output** docks below (the default), above, left or right of the documents.

To change a panel:

- **Move it.** Right-click the panel's caption and choose a side under **Position**. The same sides are in <kbd>Window</kbd> → <kbd>Server Explorer</kbd> and <kbd>Window</kbd> → <kbd>Output and Consoles</kbd>.
- **Resize it** by dragging the splitter between the panel and the documents.
- **Hide it** with **Hide** on the caption's right-click menu. Server Explorer's close button hides it too. Output's close button closes the tab in front, and the panel hides with its last tab. Hiding the Output panel keeps your consoles open. <kbd>View</kbd> → <kbd>Server Explorer</kbd> (<kbd>Ctrl</kbd>+<kbd>W</kbd>) and <kbd>View</kbd> → <kbd>Output</kbd> (<kbd>Ctrl</kbd>+<kbd>Shift</kbd>+<kbd>O</kbd>) show them again. Opening a console shows the Output panel too.

![Server Explorer docked on the right of the main window, with the Output panel below the documents](images/window-layout.png)

Remkeep Studio remembers each panel's side and size.

## Fonts

Under <kbd>Environment</kbd> → <kbd>Fonts</kbd>, choose the font and size for Server Explorer and for the Text Editor (value editors, the console and the Output window). Changes apply straight away. **Use Default** resets the one shown; **Reset to Defaults** resets both.

## Categories

Under <kbd>Environment</kbd> → <kbd>Categories</kbd>, add categories and give each a name, color and shape. Open tabs update straight away when you change them. See [Connections](connections.md#categories).

## Product updates

Under <kbd>Environment</kbd> → <kbd>Product Updates</kbd>, choose whether Remkeep Studio checks for a new version when it starts. The Microsoft Store version does not have this page: the Store updates it. See [Security & Updates](security.md#updates).

## Defaults for new connections

<kbd>Connection</kbd> → <kbd>Defaults</kbd> holds what new connections start with: the connection and execution timeouts, how many databases Server Explorer lists when a connection shows all of them, the default key filter, the namespace separators, and whether keys in folders show their short or full name. Each connection can change these on its **Advanced** tab.
