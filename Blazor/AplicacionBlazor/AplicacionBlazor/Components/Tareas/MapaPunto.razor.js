import '../../lib/leaflet/leaflet.js';
const L = globalThis.L;
const SELECT = 'Seleccionar', TILE_ERROR = 'FondoNoDisponible';
class Punto {
    constructor(element, polygon, options, callback) {
        this.callback = callback; this.closed = false; this.editable = false;
        this.map = L.map(element).setView([-32.8, -56], 7);
        this.tiles = L.tileLayer(options.urlFondo, { attribution: options.atribucion, maxZoom: 19 });
        this.tiles.on('tileerror', () => { if (!this.tileError) { this.tileError = true; this.notify(TILE_ERROR); } });
        this.tiles.addTo(this.map);
        if (polygon) {
            const layer = L.geoJSON(polygon, { interactive: false, pmIgnore: true }).addTo(this.map);
            this.map.fitBounds(layer.getBounds(), { padding: [24, 24], maxZoom: 16 });
        }
        this.map.on('click', e => {
            if (!this.editable || this.closed) return;
            const lat = Math.round(e.latlng.lat * 1e6) / 1e6;
            const lng = Math.round(e.latlng.lng * 1e6) / 1e6;
            if (lat < -90 || lat > 90 || lng < -180 || lng > 180) return;
            this.update(lat, lng, true); this.notify(SELECT, lat, lng);
        });
        this.resize = new ResizeObserver(() => { if (!this.closed) this.map.invalidateSize(); });
        this.resize.observe(element);
        this.removal = new MutationObserver(() => { if (!element.isConnected) this.dispose(); });
        this.removal.observe(document.body, { childList: true, subtree: true });
    }
    async notify(method, ...args) { if (!this.closed) { try { await this.callback.invokeMethodAsync(method, ...args); } catch {  } } }
    update(lat, lng, editable) {
        if (this.closed) return;
        this.editable = editable;
        if (lat === null || lng === null) { if (this.marker) this.map.removeLayer(this.marker); this.marker = null; return; }
        if (!Number.isFinite(lat) || !Number.isFinite(lng) || Math.abs(lat) > 90 || Math.abs(lng) > 180) return;
        if (this.marker) this.marker.setLatLng([lat, lng]);
        else this.marker = L.circleMarker([lat, lng], { radius: 8, pmIgnore: true }).addTo(this.map);
        this.map.panTo([lat, lng], { animate: false });
    }
    dispose() {
        if (this.closed) return;
        this.closed = true; this.resize.disconnect(); this.removal.disconnect(); this.tiles.off(); this.map.off(); this.map.remove();
        this.callback = null; this.map = null; this.marker = null;
    }
}
export function create(element, polygon, options, callback) { return new Punto(element, polygon, options, callback); }
