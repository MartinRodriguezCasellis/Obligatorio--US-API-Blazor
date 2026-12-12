import '../../lib/leaflet/leaflet.js';
import '../../lib/leaflet-geoman/leaflet-geoman.min.js';

const L = globalThis.L;
const CHANGED = 'NotificarCambio';
const TILE_ERROR = 'NotificarFondoNoDisponible';
const clone = value => value == null ? null : structuredClone(value);

class Mapa {
    constructor(element, geometry, editable, options, callback) {
        this.element = element;
        this.callback = callback;
        this.original = clone(geometry);
        this.editable = editable;
        this.modified = false;
        this.locked = false;
        this.disposed = false;
        this.events = new AbortController();
        this.map = L.map(element).setView([-32.8, -56], 7);
        this.map.pm.setLang('es');
        this.tiles = L.tileLayer(options.urlFondo, { attribution: options.atribucion, maxZoom: 19 });
        this.tiles.on('tileerror', () => { if (!this.tileError) { this.tileError = true; this.notify(TILE_ERROR); } });
        this.tiles.addTo(this.map);
        if (geometry) {
            const group = L.geoJSON(clone(geometry), { pmIgnore: !editable });
            this.useLayer(group.getLayers()[0]);
            this.map.fitBounds(this.layer.getBounds(), { padding: [24, 24], maxZoom: 17 });
        }
        if (editable) this.addControls();
        this.map.on('pm:drawstart', () => { this.modified = true; this.notify(CHANGED); });
        this.map.on('pm:create', e => {
            if (e.shape !== 'Polygon' || this.layer) { this.map.removeLayer(e.layer); return; }
            this.useLayer(e.layer); this.modified = true; this.updateControls(); this.notify(CHANGED);
        });
        this.resize = new ResizeObserver(() => { if (!this.disposed) this.map.invalidateSize(); });
        this.resize.observe(element);
        this.removal = new MutationObserver(() => { if (!element.isConnected) this.dispose(); });
        this.removal.observe(document.body, { childList: true, subtree: true });
    }
    async notify(method) {
        if (this.disposed) return;
        try { await this.callback.invokeMethodAsync(method); }
        catch {  }
    }
    useLayer(layer) {
        this.layer = layer.addTo(this.map);
        layer.on('pm:edit pm:vertexadded pm:vertexremoved pm:markerdragend', () => {
            if (this.locked || this.disposed) return;
            this.modified = true; this.notify(CHANGED);
        });
    }
    addControls() {
        const control = L.control({ position: 'topleft' });
        control.onAdd = () => {
            const container = L.DomUtil.create('div', 'leaflet-bar');
            this.controlContainer = container;
            L.DomEvent.disableClickPropagation(container);
            L.DomEvent.disableScrollPropagation(container);
            this.drawButton = this.button(container, 'Dibujar polígono', () => this.map.pm.enableDraw('Polygon', { allowSelfIntersection: false, snappable: false, continueDrawing: false }));
            this.editButton = this.button(container, 'Editar vértices', () => {
                if (this.layer.pm.enabled()) { this.layer.pm.disable(); this.editButton.textContent = 'Editar vértices'; }
                else { this.layer.pm.enable({ snappable: false, allowSelfIntersection: false, removeLayerBelowMinVertexCount: false }); this.editButton.textContent = 'Terminar edición'; }
            });
            this.updateControls(); return container;
        };
        this.map.addControl(control);
    }
    button(container, label, action) {
        const button = L.DomUtil.create('button', 'btn btn-light btn-sm', container);
        button.type = 'button'; button.textContent = label;
        button.style.display = 'block';
        button.addEventListener('click', () => { if (!this.locked && !this.disposed) action(); }, { signal: this.events.signal });
        return button;
    }
    updateControls() {
        if (!this.drawButton) return;
        this.drawButton.disabled = this.locked || !!this.layer;
        this.editButton.disabled = this.locked || !this.layer;
    }
    readAndLock() {
        const pending = this.map.pm.globalDrawModeEnabled();
        let geometry = clone(this.original);
        if (this.modified && this.layer) {
            const edited = this.layer.toGeoJSON(false).geometry;
            geometry = { ...(geometry ?? {}), type: 'Polygon', coordinates: edited.coordinates };
        }
        if (!pending) {
            this.locked = true;
            this.wasEditing = this.layer?.pm?.enabled() ?? false;
            this.layer?.pm?.disable(); this.updateControls();
        }
        return new Blob([JSON.stringify({ geometria: geometry, pendiente: pending, disponible: !this.disposed })], { type: 'application/json' });
    }
    unlock() {
        if (this.disposed) return;
        this.locked = false;
        if (this.wasEditing) this.layer?.pm?.enable({ snappable: false, allowSelfIntersection: false, removeLayerBelowMinVertexCount: false });
        this.wasEditing = false; this.updateControls();
    }
    dispose() {
        if (this.disposed) return;
        this.disposed = true;
        this.events.abort();
        if (this.controlContainer) L.DomEvent.off(this.controlContainer);
        this.resize?.disconnect(); this.removal?.disconnect();
        this.layer?.off(); this.tiles?.off(); this.map.off(); this.map.remove();
        this.callback = null; this.layer = null; this.map = null; this.original = null;
    }
}

export function create(element, geometry, editable, options, callback) {
    return new Mapa(element, geometry, editable, options, callback);
}
