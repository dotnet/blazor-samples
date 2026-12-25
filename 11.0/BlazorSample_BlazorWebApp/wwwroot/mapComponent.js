import 'https://api.mapbox.com/mapbox-gl-js/v1.12.0/mapbox-gl.js';

mapboxgl.accessToken = '{ACCESS TOKEN}';

export function addMapToElement(element) {
  const map = new mapboxgl.Map({
    container: element,
    style: 'mapbox://styles/mapbox/streets-v11',
    center: [-74.5, 40],
    zoom: 9
  });

  const observer = new MutationObserver(() => {
    if (!element.isConnected) {
      observer.disconnect();
      map.remove();
    }
  });
  observer.observe(document.body, { childList: true, subtree: true });

  return map;
}

export function setMapCenter(map, latitude, longitude) {
  map.setCenter([longitude, latitude]);
}
