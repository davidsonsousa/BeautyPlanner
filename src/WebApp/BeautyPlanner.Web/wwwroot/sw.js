// BeautyPlanner service worker — basic offline cache.
// Strategy: network-first for page navigations (falls back to cached shell),
// cache-first for same-origin static assets.
const CACHE = 'beautyplanner-v1';
const CORE = ['/', '/manifest.webmanifest', '/icons/icon.svg'];

self.addEventListener('install', (event) => {
    event.waitUntil(
        caches.open(CACHE)
            .then((cache) => cache.addAll(CORE))
            .then(() => self.skipWaiting())
    );
});

self.addEventListener('activate', (event) => {
    event.waitUntil(
        caches.keys()
            .then((keys) => Promise.all(keys.filter((key) => key !== CACHE).map((key) => caches.delete(key))))
            .then(() => self.clients.claim())
    );
});

self.addEventListener('fetch', (event) => {
    const request = event.request;
    if (request.method !== 'GET') {
        return;
    }

    const url = new URL(request.url);
    if (url.origin !== self.location.origin) {
        return; // never intercept cross-origin API calls
    }

    // Navigations: try network, fall back to cached app shell.
    if (request.mode === 'navigate') {
        event.respondWith(
            fetch(request)
                .then((response) => {
                    const copy = response.clone();
                    caches.open(CACHE).then((cache) => cache.put('/', copy));
                    return response;
                })
                .catch(() => caches.match('/'))
        );
        return;
    }

    // Static assets: cache-first, then network + populate cache.
    event.respondWith(
        caches.match(request).then((cached) => {
            if (cached) {
                return cached;
            }
            return fetch(request).then((response) => {
                if (response.ok && isCacheable(url.pathname)) {
                    const copy = response.clone();
                    caches.open(CACHE).then((cache) => cache.put(request, copy));
                }
                return response;
            });
        })
    );
});

function isCacheable(pathname) {
    return pathname.startsWith('/lib/')
        || pathname.startsWith('/_framework/')
        || pathname.startsWith('/icons/')
        || pathname.endsWith('.css')
        || pathname.endsWith('.js')
        || pathname.endsWith('.svg')
        || pathname.endsWith('.png');
}

self.addEventListener('message', (event) => {
    if (event.data === 'SKIP_WAITING') {
        self.skipWaiting();
    }
});
