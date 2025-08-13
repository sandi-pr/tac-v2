
var state = null;
var oldJson = null;
var firstrun = true;
function globalLoop() {
    if (!state) {
        state = {
            href: window.location.href,
            windowWidth: window.outerWidth,
            windowHeight: window.outerHeight,
            userAgent: navigator.userAgent,
            clicks: 0,
            scrolls: 0,
            layoutSize : currentBreakpoint(),
            lastClick: null,
            lastScroll: null,
            lastMove: null,
            id : sessionId
        };
    }
    if (state.clicks != clicks) {
        state.clicks = clicks;
    }
    if (state.layoutSize != currentBreakpoint()) {
        state.layoutSize = currentBreakpoint();
    }
    if (state.id != sessionId) {
        state.id = sessionId;
    }
    if (state.scrolls != scrolls) {
        state.scrolls = scrolls;
    }
    if (state.lastClick != lastClick) {
        state.lastClick = lastClick;
    }
    if (state.lastScroll != lastScroll) {
        state.lastScroll = lastScroll;
    }
    if (state.lastMove != lastMove) {
        state.lastMove = lastMove;
    }
    if (state.href != window.location.href) {
        state.href = window.location.href;
    }
    if (state.windowWidth != window.outerWidth) {
        state.windowWidth = window.outerWidth;
    }
    if (state.windowHeight != window.outerHeight) {
        state.windowHeight = window.outerHeight;
    }
    if (state.userAgent != navigator.userAgent) {
        state.userAgent = navigator.userAgent;
    }
    if (state.title != document.title) {
        state.title = document.title;
    }
    var json = JSON.stringify(state);
    if (json != oldJson) {
        try {
            oldJson = json;
            $('#state').val(json);
            selectChange(document.getElementById('state'));
        }
        catch
        {

        }
    }
    setTimeout(function () { globalLoop();}, 7500);
}
setTimeout(function () {
    globalLoop();
}, 1000);
var clicks = 0;
var scrolls = 0;
var lastClick = null;
var lastScroll = null;
var lastMove = null;
$(window).click(function () {
    clicks++;
    lastClick = new Date();
});
$(window).scroll(function () {
    scrolls++;
    lastScroll = new Date();
});
$(window).mousemove(function () {
    var now = new Date();
    if (lastMove < new Date(now.getFullYear(), now.getMonth(), now.getDate(), now.getHours(), now.getMinutes(), now.getSeconds() - 3)) {
        lastMove = new Date();
    }
});

function generateUID(length) {
    return window.btoa(Array.from(window.crypto.getRandomValues(new Uint8Array(length * 2))).map((b) => String.fromCharCode(b)).join("")).replace(/[+/]/g, "").substring(0, length);
}

$(document).change(function (e) {
    var element = e.target;
    selectChange(element);
})

$(document).on('itemAdded', function (e) {
    var element = e.target;
    selectChange(element);
});

function redirect(url) {
    window.location.href = url;
}

var LastElementDOM;
var LastValueDOM;


function getSessionId() {
    try {
        var id = window.sessionStorage["sessionId"];
        if (id) { return id; }
        id = newguid();
        window.sessionStorage["sessionId"] = id;
        return id;
    }
    catch{ return newguid();}
}

function newguid(){
    const n = Date.now();
    const r = Math.random();
    const s = String(n) + String(~~(r * 9e4) + 1e4);
    return `${s.slice(0, 8)}-${s.slice(8, 12)}-4${s.slice(12, 15)}-${[8, 9, 'a', 'b'][~~(r * 3)]}${s.slice(15, 18)}-${s.slice(s.length - 12)}`;
};
var sessionId = getSessionId();

function mutateDOM(ElementDOM, value) {
    if (LastElementDOM == ElementDOM && LastValueDOM == value)
        return false;

    LastElementDOM = ElementDOM;
    LastValueDOM = value;

    var event = new Event('change');
    ElementDOM.dispatchEvent(event);
}

function selectChange(_this) {
    if (!_this.classList.contains("dont-force-change")) {
        if (!$(_this).attr('data-container')) {

            mutateDOM(_this, _this.value);
        }
    }
}

function showModal(id) {
    console.log('modal show ' + id);
    $('#' + id).modal('show');
    try {

        $($('#' + id).find('.scrollable')[0]).perfectScrollbar('destroy');
        console.log('removed scroller ' + id);
    }
    catch{ console.log('failed to find scroller ' + id); }
    if ($('#' + id).find('.kill-scroll').length > 0) {
        $('#' + id).find('.kill-scroll').each(function (i, ob) { $(ob).removeClass('scrollable'); });
    }
    scrollerSetup();
    return true;
}

function hideModal(id) {
    $('#' + id).modal('hide');
    return true;
}

function localInfo() {
    return {
        width: $(document).width(),
        height: $(document).height(),
        url: window.location.href
    };
}


function clickRandomLink() {
    var count = $('a').length;
    var links = $('a');

    links = ['/core/view/user/home?pressuretest=true',
        '/core/view/user/directory?pressuretest=true',
        '/core/kitchensink/create?pressuretest=true',
        '/core/kitchensink/type?pressuretest=true',
        '/core/kitchensink/listing?pressuretest=true',
        '/core/kitchensink/details/bb78134a-5dde-4e25-a0c1-5827ee466812?tab=0&pressuretest=true',
        '/core/kitchensink/details/bb78134a-5dde-4e25-a0c1-5827ee466812?tab=1&pressuretest=true',
        '/core/kitchensink/details/bb78134a-5dde-4e25-a0c1-5827ee466812?tab=2&pressuretest=true',
        '/core/kitchensink/details/bb78134a-5dde-4e25-a0c1-5827ee466812?tab=3&pressuretest=true',
        '/core/view/admin/entities?pressuretest=true',
        '/core/view/admin/users?pressuretest=true',
        '/core/view/user/messaging?pressuretest=true',
        '/core/view/user/profile?pressuretest=true',
        '/core/view/admin/tasks?pressuretest=true',
        '/core/mobileapp/listing?pressuretest=true',
        '/core/mobiledevice/listing?pressuretest=true',
        '/core/kitchensink/type?tab=1&pressuretest=true',
        '/core/kitchensink/type?tab=2&pressuretest=true',
        '/core/dictionary/listing?pressuretest=true',
        '/core/kitchensink/dashboard?pressuretest=true',
        '/core/view/admin/user/21412f75-c9e7-49ae-8f84-50955f96dd90?tab=0&pressuretest=true',
        '/core/view/admin/user/21412f75-c9e7-49ae-8f84-50955f96dd90?tab=1&pressuretest=true',
        '/core/view/admin/user/21412f75-c9e7-49ae-8f84-50955f96dd90?tab=2&pressuretest=true',
        '/core/view/admin/user/21412f75-c9e7-49ae-8f84-50955f96dd90?tab=3&pressuretest=true',
        '/core/view/admin/user/21412f75-c9e7-49ae-8f84-50955f96dd90?tab=4&pressuretest=true',
        '/core/usergroup/details/4d4c0e07-382b-4760-867c-1b73ebef9a97?tab=0&pressuretest=true',
        '/core/usergroup/details/4d4c0e07-382b-4760-867c-1b73ebef9a97?tab=1&pressuretest=true',
        '/core/usergroup/details/4d4c0e07-382b-4760-867c-1b73ebef9a97?tab=2&pressuretest=true',
        '/core/view/admin/settings?pressuretest=true'];

    count = links.length;
    // get a random number between 0 and the number of links
    var randIdx = Math.random() * count;
    // round it, so it can be used as array index
    randIdx = parseInt(randIdx, 10);
    // construct the link to be opened
    var link = links[randIdx];
    console.log(link);
    //$(link).trigger('click');
    window.location.href = link;
    setTimeout(function () {
        // clickRandomLink();
    }, 5009);
}

function resetModalScrollers() {

}

function openDock(command) {
    document.getElementById('dock-command-relay').value = command;
    selectChange(document.getElementById('dock-command-relay'));
}
function lightbox(src) {
    var lightbox = lity('<img src="' + src + '" />');
}

function scrollerSetup() {
   // $('.scrollable').perfectScrollbar({ minScrollbarLength: 100 });
   // $('.aside-body').perfectScrollbar();
}

function refresh() {
    window.location.reload();
}

function scrollPosition(id) {
    var elem = document.getElementById(id);
    console.log('scrollHeight:' + elem.scrollHeight + '   scrollTop:' + elem.scrollTop + ' actual height:' + $(elem).height());
    var ob = { height: parseInt(elem.scrollHeight), scroll: parseInt(elem.scrollTop), id: elem.id, elementHeight: parseInt($(elem).height()) };
    console.log(JSON.stringify(ob));
    return ob;
}

function scrollToBottom(id) {
    var elem = document.getElementById(id);
    elem.scrollTop = elem.scrollHeight;
    return true;
}

function scrollToTop(id) {
    var elem = document.getElementById(id);
    elem.scrollTop = 0;
    return true;
}
var roomHasSetup = false;
var chatBottom = true;
var chatDraw = 0;
function roomSetup() {
    if (roomHasSetup == false) {
        roomHasSetup = true;
        var chatScroll = 0;
        $('#chat-content').arrive('.media-chat', function () {
            var $newElem = $(this);
            console.log('Message added to');
            if (chatBottom || chatDraw < 2) {
                scrollToBottom('chat-content');
              //  console.log('Scrolling to bottom');
            } else {
             //   console.log('Not scrolling to bottom');
            }
            chatDraw++;
        });
        $('#chat-content').scroll(function () {
            var scroll = $('#chat-content').scrollTop();
            var containerHeight = $('#chat-content').height();
            var scrollSize = $('#chat-content')[0].scrollHeight;
            var isbottom = ((scroll + 30)) > (scrollSize - containerHeight);
            chatBottom = isbottom;
           // console.log('Scroll:' + scroll + '  Container Height:' + containerHeight + ' Scroll Size:' + scrollSize + '  Is bottom:' + isbottom);
        });
    }
    else {
        scrollToTop('chat-content');
        chatBottom = true;
        chatDraw = 0;
        $('#chat-content').find('.ps-scrollbar-y-rail').css('top', '0px');
    }
    $('.publisher-input').focus();
    return true;
}

function findBottom(id) {
    var elem = document.getElementById(id);
    elem.scrollTop = 0;
    elem.scrollTop = elem.scrollHeight;
    return true;
}

var toastShowing = false;
$('.toast').on('hidden.bs.toast', function () {
    console.log('toast gone');
    toastShowing = false;
});
$('.toast').on('shown.bs.toast', function () {
    console.log('toast here');
    toastShowing = true;
});

function showToast(title, message, url, action, duration, color, icon, onclick) {
    if (toastShowing) {
        setTimeout(function () { showToast(title, message, url, action, duration, color, icon); }, 1000);
    } else {
        if (false) {
            app.toast(message, {
                actionTitle: title,
                actionUrl: url,
                actionColor: color,
                duration: duration
            });
        }
        $('#toast-message').html(message);
        $('#toast-action').attr('href', url);
        $('#toast-action').attr('onclick', onclick);
        $('#toast-title').html(title);
        $('#toast-action').html(action);
        $('.toast').toast('show');
    }

    return true;
}

function printHtml(html) {
    $('#print-area').html(html);
    printJS('print-area', 'html');
    $('#print-area').html('');
}

function printJson(json) {
    printJS({ printable: json, type: 'json' })
}

function saveElementScreenshot(elementId, filename) {
    var element = document.getElementById(elementId);
    html2canvas(element).then(function (canvas) {
        canv = canvas;
        canvas.toBlob(function (blob) {
            screenshotBlob = blob;
            saveAs(blob, filename + '.png');
        });
    });
}

function screenshotElementWithId(id) {
    var element = document.getElementById(id);
    return new Promise(function (resolve, reject) {
        html2canvas(element).then(function (canvas) {
            canv = canvas;
            canvas.toBlob(function (blob) {
                screenshotBlob = blob;
                var reader = new FileReader();
                reader.readAsDataURL(blob);
                reader.onloadend = function () {
                    var base64data = reader.result;
                    resolve(base64data)
                }
            });
        });
    });
}

function screenshot() {
    var element = document.getElementsByTagName('body')[0];
    return new Promise(function (resolve, reject) {
        html2canvas(element).then(function (canvas) {
            canv = canvas;
            canvas.toBlob(function (blob) {
                screenshotBlob = blob;
                var reader = new FileReader();
                reader.readAsDataURL(blob);
                reader.onloadend = function () {
                    var base64data = reader.result;
                    resolve(base64data)
                }
            });
        });
    });
}

function getHtml() {
    return $('html').html();
}

//
function contentChanged() {
    app.initCorePlugins();
    updateCounters();
    updateRowAvatars();
    fillHeights();
    resizeKanban();
    resizeCoreTables();
    initDraggables();
    var e = document.createEvent('Event'); e.initEvent("scroll", true, true); window.dispatchEvent(e);
}

function updateRowAvatars() {
    $('.row-avatar').each(function (i, ob) {
        if ($(ob).attr('data-status') == 'pending') {
            var avatar = $(ob).find('img')[0];
            avatar.onload = function () {
                $(avatar).show();
                var icon = $(ob).find('i')[0];
                $(icon).hide();
                $(ob).attr('data-status', 'loaded');
                if ($(ob).attr('class').indexOf('avatar-lg') != -1) {
                    $(ob).attr('class', 'avatar avatar-lg row-avatar');
                }
                else if ($(ob).attr('class').indexOf('avatar-xl') != -1) {
                    $(ob).attr('class', 'avatar avatar-xl row-avatar');
                }
                else {
                    $(ob).attr('class', 'avatar avatar-xxl row-avatar');
                }
            };
            avatar.onerror = function () {
                $(ob).attr('data-status', 'failed');
            };
            $(avatar).attr('src', $(ob).attr('data-location'));
        }
    });
}
var updating = false;
function updateCounters() {
    if (updating == false) {
        updating = true;
        setTimeout(function () {
            $('.addon-counter').each(function (i, counter) {
                if (!$(counter).hasClass('done')) {
                    var counterType = $(counter).attr('data-counter-type');
                    var type = $(counter).attr('data-type');
                    var id = $(counter).attr('data-id');
                    $.get('/core/' + type + '/EntityCounter/' + id + '?counter=' + counterType, function (data) {
                        if (data && data != '0' && data != 0) {
                            $(counter).find('.info-cell').html(data);
                            $(counter).css('display', 'inline');
                            $(counter).addClass('done');
                        }
                        else { $(counter).css('display', 'none'); }
                    });
                }
            })
        }, 1000);
        updating = false;
    }
}

var maps = new Array();
var mapInstances = new Object();

function setGoogleMapCentre(id, lat, lon) {
    var map = mapInstances[id];
    map.setCenter(new google.maps.LatLng(lat, lon));
}


function showLoading(text) {
    console.log('loading');
    $('.fs-loader').show();
    if (!text) { text = '';}
    $('#loading-text').html(text);
}

$(window).resize(function () {
    resizeListingMap();
});
function hideLoading() {
    console.log('finished loading');
    $('.fs-loader').hide();
    $('#loading-text').html('');
}
var markers = {};
var lines = {};
var lineCount = 0;
var markerCount = 0;
function addMapMarker(mapid, id, lat, lon, draggable, html) {
    markerCount++;
    var map = mapInstances[mapid];
    var pos = new google.maps.LatLng(lat, lon);
    if (markers[id] != null) {
        markers[id].setMap(null);
    }
    //var marker = new HtmlMapMarker(map, pos, '<div class="map-pin"><i class="fad fa-globe"></i></div>');
    // var marker = new HtmlMapMarker(map, pos, "<div><div class='pin pin-info'><div class='pin-inner'><i class='fa fa-users'></i></div></div><div class='pulse'></div></div>");
    var marker = new HtmlMapMarker(map, pos, html);
    marker.coreid = id;
    marker.onclick = function () {
        markerClick(mapid, marker);
    };

    markers[id] = marker;

    if (draggable) {
        marker.ondrag = function () {
            mapMarkerDragend(map, mapid, markers[id]);
        };
    }
}

function addMapLine(mapid, model) {
    lineCount++;
    var map = mapInstances[mapid];
    var decodedPath = google.maps.geometry.encoding.decodePath(model.Polyline);

    var line = new google.maps.Polyline({
        path: decodedPath,
        strokeColor: model.Color,
        strokeOpacity: model.Opacity,
        strokeWeight: model.Thickness,
        zIndex: 9999
    });
    line.setMap(map);

    lines[model.Id] = line;
    if (model.Title) {
        var infoWindow = new google.maps.InfoWindow();
        // Open the InfoWindow on mouseover:
        google.maps.event.addListener(line, 'mouseover', function (e) {
            infoWindow.setPosition(e.latLng);
            infoWindow.setContent(model.Title);
            infoWindow.open(map);
        });

        // Close the InfoWindow on mouseout:
        google.maps.event.addListener(line, 'mouseout', function () {
            infoWindow.close();
        });
    }
}

function addMapMarkerOLD(mapid, id, title, lat, lon, icon, draggable) {
    console.log('add pin: ' + id);
    console.log(icon);
    markerCount++;
    var map = mapInstances[mapid];
    var image = {
        url: icon,
        origin: new google.maps.Point(0, 0),
        size: new google.maps.Size(25, 37),
        scaledSize: new google.maps.Size(25, 37),
        anchor: new google.maps.Point(12, 18),
    };

    var marker = new google.maps.Marker({
        position: new google.maps.LatLng(lat, lon),
        map: map,
        title: title,
        coreid: id,
        icon: image,
        draggable: draggable,
    });
    markers[id] = marker;
    marker.addListener('click', function () {
        markerClick(mapid, marker);
    });
    if (draggable) {
        google.maps.event.addListener(marker, 'dragend',
            function (marker) {
                mapMarkerDragend(map, mapid, markers[id]);
            }
        );
    }
}
function mapMarkerDragend(map, mapid, marker) {
    console.log('drag end');
    console.log(marker);
    console.log(marker.coreid);
    console.log(marker.latLng);
    var latLng = marker.position;
    var lat = latLng.lat();
    var lon = latLng.lng();
    mapMarkerMoved(mapid, marker.coreid, lat, lon)
}
function mapMarkerMoved(mapid, id, lat, lon) {
    if (document.getElementById(mapid + "_event_MarkerDragged")) {
        console.log('sending move');
        document.getElementById(mapid + "_event_MarkerDragged").value = id + "," + lat + "," + lon;
        selectChange(document.getElementById(mapid + "_event_MarkerDragged"));
        setTimeout(function () { document.getElementById(mapid + "_event_MarkerDragged").value = ''; selectChange(document.getElementById(mapid + "_event_OnMarkerClicked")); }, 500);
    }
    contentChanged();
}
function moveMapMarker(id, lat, lon) {
    var marker = markers[id];
    marker.setPosition(new google.maps.LatLng(lat, lon));
}
function addMapMarkers(mapid, json) {
    var items = JSON.parse(json);
    console.log(items);
    var x = 0;
    $(items).each(function (i, m) {
        addMapMarker(mapid, m.Id, m.Lat, m.Lon, m.Draggable, m.Html);
        x++;
    });
    console.log('added ' + x + ' markers');
    contentChanged();
}
function addMapLines(mapid, json) {
    var items = JSON.parse(json);
    console.log(items);
    var x = 0;
    $(items).each(function (i, m) {
        addMapLine(mapid, m);
        x++;
    });
    console.log('added ' + x + ' lines');
    contentChanged();
}
function markerClick(mapid, marker) {
    console.log('map:' + mapid + ' marker:' + marker.coreid + ' clicked!');
    if (document.getElementById(mapid + "_event_OnMarkerClicked")) {
        console.log('sending click');
        document.getElementById(mapid + "_event_OnMarkerClicked").value = marker.coreid;
        selectChange(document.getElementById(mapid + "_event_OnMarkerClicked"));
        setTimeout(function () { document.getElementById(mapid + "_event_OnMarkerClicked").value = ''; selectChange(document.getElementById(mapid + "_event_OnMarkerClicked")); }, 500);
    }
}

function removeMapMarker(id) {
    try {
        marker = markers[id];
        marker.setMap(null);
        markers[id] = null;
        markerCount--;

    } catch { }
}

function removeMapLines(id) {
    try {
        line = lines[id];
        line.setMap(null);
        line[id] = null;
        lineCount--;

    } catch { }
}

$(window).resize(function () {
    var height = $(window).height();
    var nheight = height - (3 * 65);
    $('#chat-contenat').css('max-height', nheight);
    $('#chat-contenat').css('height', nheight);
});

function resizeListingMap() {
    $('.map-listing').each(function (i, ob) {
        var footerHeight = 55;
        var headerHeight = $('.map-listing').offset().top;
        var windowHeight = $(window).height();
        var height = ((windowHeight - headerHeight) - footerHeight) - 20;
        $(ob).height(height);
    })
}

function removeMapMarkers(ids) {
    var items = ids.split(',');
    var x = 0;
    $(items).each(function (i, ob) {
        removeMapMarker(ob);
        x++;
    });
    console.log('removed ' + x + ' markers');
}

function removeMapLines(ids) {
    var items = ids.split(',');
    var x = 0;
    $(items).each(function (i, ob) {
        removeMapLine(ob);
        x++;
    });
    console.log('removed ' + x + ' lines');
}

function setMapZoom(mapid, zoom) {
    var map = mapInstances[mapid];
    map.setZoom(zoom);
}

function setMapZoom(mapid, zoom) {
    var map = mapInstances[mapid];
    map.setZoom(zoom);
}

function setMapCenter(mapid, location) {
    var map = mapInstances[mapid];
    map.setCenter(new google.maps.LatLng(location.Latitude, location.Longitude));
}

function updateRemoteMap(map, id) {
    var lat = map.getCenter().lat();
    var lon = map.getCenter().lng();

    var bounds = map.getBounds();
    var start = bounds.getNorthEast();
    var end = bounds.getSouthWest();
    var center = map.getCenter();
    var distStart = google.maps.geometry.spherical.computeDistanceBetween(center, start) / 1000.0;
    var distEnd = google.maps.geometry.spherical.computeDistanceBetween(center, end) / 1000.0;

    if (document.getElementById(id + "_event_OnCenterChanged")) {
        $("#" + id + "_event_PinCount").val(markerCount);

        document.getElementById(id + "_event_Boundschanged").value = (distStart + distEnd);
        selectChange(document.getElementById(id + "_event_Boundschanged"));

        document.getElementById(id + "_event_OnCenterChanged").value = lat + "," + lon;
        selectChange(document.getElementById(id + "_event_OnCenterChanged"));

        document.getElementById(id + "_event_OnZoomChanged").value = map.getZoom();
        selectChange(document.getElementById(id + "_event_OnZoomChanged"));
    }
}

function initGoogleMap(id, lat, lon, zoom) {
    console.log('setup map: ' + id);
    if (!maps.includes(id)) {
        maps.push(id);
        map = new google.maps.Map(document.getElementById(id), {
            center: { lat: lat, lng: lon },
            zoom: zoom,
            disableDefaultUI: true,
            gestureHandling: 'greedy',
            draggable: true,
        });
        $.get('/_content/MoltenCore.Web.UI/assets/css/app-map.json', function (styles) {
            map.setOptions({
                styles
            });
        });
        mapInstances[id] = map;
        map.addListener('dragend', function () {
            console.log(id + ' map changed');
            var lat = map.getCenter().lat();
            var lon = map.getCenter().lng();
            if (document.getElementById(id + '_input')) {
                $('#' + id + '_input').val(lat + ',' + lon);
                selectChange(document.getElementById(id + '_input'));
            }

            updateRemoteMap(map, id);
        });

        map.addListener('zoom_changed', function () {
            console.log(id + ' map changed');
            if (document.getElementById(id + '_input')) {
                var lat = map.getCenter().lat();
                var lon = map.getCenter().lng();
                $('#' + id + '_input').val(lat + ',' + lon);
                selectChange(document.getElementById(id + '_input'));
            }

            updateRemoteMap(map, id);
        });

        map.addListener('bounds_changed', function () {
            //updateRemoteMap(map, id);
        });

        map.addListener('idle', function () {
            contentChanged();

        });

        map.addListener('rightclick', function () {

        });

        map.addListener('center_changed', function () {
         
        });
    }
    else {
        var map = mapInstances[id];
        map.setCenter(new google.maps.LatLng(lat, lon));
    }
    setTimeout(function () {
        resizeListingMap();
        updateRemoteMap(map, id);
    }, 400);

}

function mapMarkerFinishedMoving(marker) {
    console.log(marker);
}
var doc = this;
HtmlMapMarker.prototype = new google.maps.OverlayView();
HtmlMapMarker.prototype.onAdd = function () {
    var container = document.createElement('div'),
        that = this;

    if (typeof this.get('content').nodeName !== 'undefined') {
        container.appendChild(this.get('content'));
    } else {
        if (typeof this.get('content') === 'string') {
            container.innerHTML = this.get('content');
        } else {
            return;
        }
    }
    container.style.position = 'absolute';
    container.draggable = true;
    google.maps.event.addDomListener(this.get('map').getDiv(), 'mouseleave', function () {
        if (that.get('ondrag') == null) { return; }
        google.maps.event.trigger(container, 'mouseup');
    });
    google.maps.event.addDomListener(container, 'mousedown', function (e) {
        that.set('locationAtMouseDown', that.get('position'));
        if (that.get('ondrag') == null) { return; }
        this.style.cursor = 'move';
        that.map.set('draggable', false);
        that.set('origin', e);

        that.moveHandler = google.maps.event.addDomListener(that.get('map').getDiv(),  'mousemove',  function (e) {
                var origin = that.get('origin'),
                    left = origin.clientX - e.clientX,
                    top = origin.clientY - e.clientY,
                    pos = that.getProjection()
                        .fromLatLngToDivPixel(that.get('position')),
                    latLng = that.getProjection()
                        .fromDivPixelToLatLng(new google.maps.Point(pos.x - left,
                            pos.y - top));
                that.set('origin', e);
                that.set('position', latLng);
            that.draw();
            });
    });
    google.maps.event.addDomListener(container, 'mouseup', function () {
        if (that.map == null) { return;}
        if (that.get('onclick') != null) {
            mapMarkerFinishedMoving(that);
            if (that.get('locationAtMouseDown')) {
                if (that.get('locationAtMouseDown').lat() == that.get('position').lat()) {
                    
                    console.log('onclick == no mov so will trigger handler');
                    that.get('onclick')();
                }
            }
        } else { console.log('onclick == null'); }
        if (that.get('ondrag') == null) { return; }
        that.map.set('draggable', true);
        this.style.cursor = 'default';
        google.maps.event.removeListener(that.moveHandler);
        if (that.get('locationAtMouseDown')) {
            if (that.get('locationAtMouseDown').lat() != that.get('position').lat()) {
                that.get('ondrag')(that.get('position'));
            }
        }
        that.set('locationAtMouseDown', null)
    });


    this.set('container', container)
    this.getPanes().floatPane.appendChild(container);
};
function HtmlMapMarker(map, position, content, onclick, ondrag) {
    if (typeof draw === 'function') {
        this.draw = draw;
    }
    this.setValues({
        position: position,
        container: null,
        content: content,
        map: map,
        onclick: onclick,
        ondrag: ondrag,
        anchorx: 0.5,
        anchory: 0.95
    });
}
HtmlMapMarker.prototype.draw = function () {
    var pos = this.getProjection().fromLatLngToDivPixel(this.get('position'));
    var x = pos.x - (this.get('container').offsetWidth * this.get('anchorx'));
    var y = pos.y - (this.get('container').offsetHeight * this.get('anchory'));
    this.get('container').style.left = x + 'px';
    this.get('container').style.top = y + 'px';
};
HtmlMapMarker.prototype.onRemove = function () {
    this.get('container').parentNode.removeChild(this.get('container'));
    this.set('container', null)
};

$(document).ready(function () {
    var override = 'fad';
    $('.fa').addClass(override).removeClass('fa');
    $('.fal').addClass(override).removeClass('fal');
    $('.fas').addClass(override).removeClass('fas');
    $('.far').addClass(override).removeClass('far');
   // $('.fad').addClass(override).removeClass('fad');
});

function lightboxText(src) {
    var lightbox = lity('<div style="width: 80vw;height: 80vh;margin:auto;"><textarea disabled style="width:100%;height:100%;background: white;padding: 10px;color: black;">' + src + '</textarea></div>');
}

function lightboxMp4(src) {
    var lightbox = lity('<div style="width: 80vw;margin:auto;"><video autoplay controls style="width:100%;"><source src="' + src + '" type="video/mp4"></video></div>');
}

function lightboxMp3(src) {
    var lightbox = lity('<div style="width: 80vw;margin:auto;"><audio autoplay controls style="width:100%;"><source src="' + src + '" type="audio/mp3"></audio></div>');
}

function lightboxHtml(src) {
    var lightbox = lity(src);
}

function fixModalOverflow(id) {
    var body = $($('#' + id).find('.modal-body')[0]);
    var height = $('#' + id).find('.modal-body')[0].scrollHeight;
    var screen80 = (window.innerHeight / 100) * 80;
    if (height < screen80) {
        body.style('overflow', 'display');
    }
    else {

    }
    console.log('fixModalOverflow');
    return true;
}

function getWindowHeight() {
    return $(window).height();
}

function getTopOffset(id) {
    return $('#'+id).offset().top;
}

function playSound(path) {
    console.log('sound: ' + path);
    var audio = new Audio(path);
    audio.play();
    return true;
}
var consoleSetup = false;
function consoleOutput(str) {
    var html = "<div class='console-line'>" + str + "</div>";
    $('#console-output').prepend(html);
    if (!consoleSetup) {
        consoleSetup = true;
        fillHeights();
    }
}

$(window).resize(function () {
    fillHeights();
});

function fillHeights() {
    $('.fill-height').each(function (i, ob) {
        var top = $(ob).offset().top;
        var height = $(window).height();
        var margin = 90;
        console.log('top:' + top + '   height:' + height + '   margin:' + margin);
        $(ob).height((height - top) - margin);
        console.log(i);
    });
}



function checkIfBlock(s) {
    var s = "block" == $(s).css("display");
    return s;
}
function checkSize() {
    (xs = checkIfBlock(".breakpoint-check .xs")),
        (sm = checkIfBlock(".breakpoint-check .sm")),
        (md = checkIfBlock(".breakpoint-check .md")),
        (lg = checkIfBlock(".breakpoint-check .lg")),
        (xl = checkIfBlock(".breakpoint-check .xl")),
        (xxl = checkIfBlock(".breakpoint-check .xxl")),
        (xxxl = checkIfBlock(".breakpoint-check .xxxl")),
        1 == xs && ((breakpoint = "xs - <576px"),  $("body").removeClass("xs sm md lg xl").addClass("xs")),
        1 == sm && ((breakpoint = "sm - ≥576px"),  $("body").removeClass("xs sm md lg xl").addClass("sm")),
        1 == md && ((breakpoint = "md - ≥768px"),  $("body").removeClass("xs sm md lg xl").addClass("md")),
        1 == lg && ((breakpoint = "lg - ≥992px"),  $("body").removeClass("xs sm md lg xl").addClass("lg")),
        1 == xl && ((breakpoint = "xl - ≥1200px"),  $("body").removeClass("xs sm md lg xl").addClass("xl")),
        1 == xxl && ((breakpoint = "xxl - ≥1570px"),  $("body").removeClass("xs sm md lg xl xxl").addClass("xxl")),
        1 == xxxl && ((breakpoint = "xxxl - ≥1900px"),  $("body").removeClass("xs sm md lg xl xxl xxxl").addClass("xxxl"));
    Cookies.set('layoutSize', currentBreakpoint())
}
var xs, sm, md, lg, xl, xxl, xxxl, breakpoint;
$(document).ready(function () {
    $("body").append(
        "<div style='display:none;' class='breakpoint-check'><span class='xs d-block d-sm-inline'></span><span class='sm d-sm-block d-md-inline'></span><span class='md d-md-block d-lg-inline'></span><span class='lg d-lg-block d-xl-inline'></span><span class='xl d-xl-block'></span><span class='xxl d-xxl-block'></span><span class='xxxl d-xxxl-block'></span></div>"
    ),
        checkSize();
}),
$(window).resize(function () {
    checkSize();
});

function currentBreakpoint() {
    if (xxxl) { return 'xxxl'; }
    if (xxl) { return 'xxl'; }
    if (xl) { return 'xl'; }
    if (lg) { return 'lg'; }
    if (md) { return 'md'; }
    if (sm) { return 'sm'; }
    if (xs) { return 'xs'; }
}

/*! js-cookie v3.0.0-rc.1 | MIT */
!(function (e, t) {
    "object" == typeof exports && "undefined" != typeof module
        ? (module.exports = t())
        : "function" == typeof define && define.amd
            ? define(t)
            : ((e = e || self),
                (function () {
                    var n = e.Cookies,
                        r = (e.Cookies = t());
                    r.noConflict = function () {
                        return (e.Cookies = n), r;
                    };
                })());
})(this, function () {
    "use strict";
    function e(e) {
        for (var t = 1; t < arguments.length; t++) {
            var n = arguments[t];
            for (var r in n) e[r] = n[r];
        }
        return e;
    }
    var t = {
        read: function (e) {
            return e.replace(/(%[\dA-F]{2})+/gi, decodeURIComponent);
        },
        write: function (e) {
            return encodeURIComponent(e).replace(/%(2[346BF]|3[AC-F]|40|5[BDE]|60|7[BCD])/g, decodeURIComponent);
        },
    };
    return (function n(r, o) {
        function i(t, n, i) {
            if ("undefined" != typeof document) {
                "number" == typeof (i = e({}, o, i)).expires && (i.expires = new Date(Date.now() + 864e5 * i.expires)),
                    i.expires && (i.expires = i.expires.toUTCString()),
                    (t = encodeURIComponent(t)
                        .replace(/%(2[346B]|5E|60|7C)/g, decodeURIComponent)
                        .replace(/[()]/g, escape)),
                    (n = r.write(n, t));
                var c = "";
                for (var u in i) i[u] && ((c += "; " + u), !0 !== i[u] && (c += "=" + i[u].split(";")[0]));
                return (document.cookie = t + "=" + n + c);
            }
        }
        return Object.create(
            {
                set: i,
                get: function (e) {
                    if ("undefined" != typeof document && (!arguments.length || e)) {
                        for (var n = document.cookie ? document.cookie.split("; ") : [], o = {}, i = 0; i < n.length; i++) {
                            var c = n[i].split("="),
                                u = c.slice(1).join("=");
                            '"' === u[0] && (u = u.slice(1, -1));
                            try {
                                var f = t.read(c[0]);
                                if (((o[f] = r.read(u, f)), e === f)) break;
                            } catch (e) { }
                        }
                        return e ? o[e] : o;
                    }
                },
                remove: function (t, n) {
                    i(t, "", e({}, n, { expires: -1 }));
                },
                withAttributes: function (t) {
                    return n(this.converter, e({}, this.attributes, t));
                },
                withConverter: function (t) {
                    return n(e({}, this.converter, t), this.attributes);
                },
            },
            { attributes: { value: Object.freeze(o) }, converter: { value: Object.freeze(r) } }
        );
    })(t, { path: "/" });
});
(function ($) {
    $('.dropdown-menu a.dropdown-toggle').on('click', function (e) {
        if (!$(this).next().hasClass('show')) {
            $(this).parents('.dropdown-menu').first().find('.show').removeClass("show");
        }
        var $subMenu = $(this).next(".dropdown-menu");
        $subMenu.toggleClass('show');

        $(this).parents('li.nav-item.dropdown.show').on('hidden.bs.dropdown', function (e) {
            $('.dropdown-submenu .show').removeClass("show");
        });

        return false;
    });
})(jQuery)

// hold onto the drop down menu                                             
var dropdownMenu;
var dropdownMenuParent;
// and when you show it, move it to the body                                     
$(window).on('show.bs.dropdown', function (e) {

    // grab the menu        
    dropdownMenu = $(e.target).find('.dropdown-menu');
    dropdownMenuParent = $(dropdownMenu).parent();
    if ($(dropdownMenuParent).hasClass('breakout')) {
        // detach it and append it to the body
        $('body').append(dropdownMenu.detach());

        // grab the new offset position
        var eOffset = $(e.target).offset();

        // make sure to place it where it would normally go (this could be improved)
        dropdownMenu.css({
            'display': 'block',
            'top': eOffset.top + $(e.target).outerHeight(),
            'left': eOffset.left
        });
    }

});

// and when you hide it, reattach the drop down, and hide it normally                                                   
$(window).on('hide.bs.dropdown', function (e) {
    if ($(dropdownMenuParent).hasClass('breakout')) {
        $(e.target).append(dropdownMenu.detach());
        dropdownMenu.hide();
    }
});

$(window).resize(function () {
    resizeCoreTables();
});

function resizeCoreTables() {
    /*
    var maxHeight = $(window).height();
    maxHeight = maxHeight - 187;//header
    maxHeight = maxHeight - 40;//buttons
    maxHeight = maxHeight - 60;//padding x 3
    maxHeight = maxHeight - 56;//footer
    $('.table-responsive-core').css('min-height', maxHeight - 90);
    console.log('table-' + (maxHeight));*/
}
var signaturePads = new Object();
function setupSignaturePad(id) {
    var canvas = document.querySelector("#" + id);
    var width = $("#" + id).parent().width();
    var height = 300;
    $('#' + id).attr('width', width);
    $('#' + id).attr('height', height);
    var signaturePad = new SignaturePad(canvas, {
        penColor: "rgb(0,0,0)",
        backgroundColor: "rgb(255,255,255)"
    });
    signaturePads[id] = signaturePad;
}

function getSignatureFromPad(id) {
    var pad = signaturePads[id];
    var data = pad.toDataURL("image/jpeg");
    return data;
}

function loadSignatureToPad(id, dataurl) {
    var pad = signaturePads[id];
    pad.fromDataURL(dataurl);
}

function clearSignaturePad(id) {
    var pad = signaturePads[id];
    pad.clear();
}

function signatureIsEmpty(id) {
    var pad = signaturePads[id];
    var data = pad.isEmpty();
    return data;
}

function destroySignaturePad() {
    var pad = signaturePads[id];
    pad.clear();
    pad.off();
    pad[id] = null;
}

var scanners = new Object();

function setupQrScan(id) {
    var scanner = new Html5QrcodeScanner(id, { fps: 10, qrbox: { width: 250, height: 250 } }, false);
    scanner.render(function (decodedText, decodedResult) {
        onScanSuccess(id, decodedText, decodedResult);
    }, function (id, error) {
        onScanFailure(id, error);
    });
    scanners[id] = scanner;
    setTimeout(function () {
        //$($('#' + id).children()[0]).html('');
        $($('#' + id).children()[2]).addClass('inner');
    }, 500);
}

function onScanSuccess(id, decodedText, decodedResult) {
    // handle the scanned code as you like, for example:
    console.log(`Code matched = ${decodedText}`, decodedResult);
    var scanner = scanners[id];
    $('#' + id + '_value').val(decodedText);
    mutateDOM($('#' + id + '_value')[0], decodedText)
    scanner.html5Qrcode.stop();
}

function onScanFailure(id, error) {

}

function setupWebCam(id) {
    var width = $('#' + id).parent().parent().width();
    Webcam.set({
        width: width,
        height: (width / 16) * 9,
        dest_width: 1920,
        dest_height: 1080,
        image_format: 'jpeg',
        jpeg_quality: 90
    });
    Webcam.attach('#' + id);
}


function webCamSnapshot(id) {
    Webcam.snap(function (data_uri) {
        $('#' + id + '_cam_img').attr('src', data_uri);
        $('#' + id + '_value').val(data_uri);
        mutateDOM($('#' + id + '_value')[0], data_uri)
    });
}

function imageUploadContentchanged(id, input) {
    if (input.files.length == 0) { return;}
        showLoading();
    var reader = new FileReader();
    var file = input.files[0];
    if (file.name.toLowerCase().indexOf('.jpeg') != -1 || file.name.toLowerCase().indexOf('.jpg') != -1 || file.name.toLowerCase().indexOf('.png') != -1) { }else {
        $(input).val(null);
        hideLoading();
        return;
    }
    reader.onloadend = async function () {
        let img = new Image();
        await new Promise(r => img.onload = r, img.src = reader.result);
        var canvas = document.createElement("canvas");
        var ctx = canvas.getContext("2d");
        ctx.drawImage(img, 0, 0);

        var width = img.naturalWidth;
        var height = img.naturalHeight;

        var MAX_WIDTH = 1500;
        var MAX_HEIGHT = 1500;

        // Add the resizing logic
        if (width > height) {
            if (width > MAX_WIDTH) {
                height *= MAX_WIDTH / width;
                width = MAX_WIDTH;
            }
        } else {
            if (height > MAX_HEIGHT) {
                width *= MAX_HEIGHT / height;
                height = MAX_HEIGHT;
            }
        }

        //Specify the resizing result
        canvas.width = width;
        canvas.height = height;
        var ctx = canvas.getContext("2d");
        ctx.drawImage(img, 0, 0, width, height);

        var dataurl = canvas.toDataURL(file.type);
        $('#' + id + '_value').val(dataurl);
        $('#' + id + '_img').attr('src',dataurl);
        mutateDOM($('#' + id + '_value')[0], dataurl);
        input.files = new DataTransfer().files;
        hideLoading();
    }
    if (file) {
        reader.readAsDataURL(file);
    } else {
        preview.src = "";
    }
}

function viewNotification(id) {
    $('#notification-host').val(id);
    selectChange($('#notification-host')[0]);
}
var lastProcess = null;
function processConnectionsRender(model) {
    $('connection').remove();
    lastProcess = model;
    console.log(model);
    var i = 100;
    $(model).each(function () {
        i++;
        var parent = this.parent;
        $(this.connections).each(function () {
            i++;
            var pid = "pcon_" + i;
            var pcont = '<div class="col" id="' + pid + '"></div>';

            if (this.class == 'sidestep') {
                $('#' + parent + '_top').append(pcont);
            } else {
                $('#' + parent).append(pcont);
            }


            var id = "con_" + i;
            var cont = '<div class="col con-col" id="' + id + '"></div>';
            $('#'+this.to).append(cont);

            console.log('#' + id + '  ' + '#' + this.to);
            $('#' + id).connections({ to: '#' + pid, class : 'connection ' + this.class });
        });
    });
}

function showReport(id) {
    $('#report-host').val(id);
    selectChange($('#report-host')[0]);
}

function updateAutoMaps() {
    $('.auto-map').each(function () {
        if ($(this).attr('data-done') != 'done') {
            try {
                initGoogleMap($(this).attr('id'), parseFloat($(this).attr('data-lat')), parseFloat($(this).attr('data-lon')), parseFloat($(this).attr('data-zoom')));
                $(this).attr('data-done', 'done');
                addMapMarker($(this).attr('id'), $(this).attr('id') + '1', parseFloat($(this).attr('data-lat')), parseFloat($(this).attr('data-lon')), false, '<div style="border:1px solid black;opacity:0.75;background:red;height:10px;width:10px;border-radius:50%;"></div>');
            } catch { }
        }

    });
}

var lastKanBanDrag = null;
function kanbanCardDragged(sender, ev) {
    $('.kanban').attr('style', 'overflow-x:auto;cursor: grab;');
    lastKanBanDrag = sender;
    console.log(ev);
    console.log('Dragged: ' + $(sender).attr('id'));

    var done = false;
    var depth = 0;
    while (!done) {
        if (!$(sender).hasClass('kanban-lane')) {
            sender = $(sender).parent()[0];
        } else {
            done = true;
        }
        depth++;
        if (depth > 10) { done = true; }
    }


    var lane = $(sender).attr('data-lane');
    var validLane = $(sender).attr('data-valid-lanes');
    var lanes = validLane.split(',');
    $(lanes).each(function () {
        var labeOb = $('#' + 'lane_' + this);
        if (labeOb.length > 0) {
            labeOb = labeOb[0];
            $(labeOb).addClass('un-hidden-kanban');
        }
    });

    $('.kanban-lane').each(function () {
        var aLane = $(this).attr('data-lane');
        if (aLane != lane && !lanes.includes(aLane)) {
            $(this).addClass('invalid-kanban');
        }
    });
}

function kanbanCardDragEnded(sender, ev) {
    $('.kanban').attr('style', 'overflow-x:auto;');
    setTimeout(function () {
        $('.invalid-kanban').removeClass('invalid-kanban');
        $('.un-hidden-kanban').removeClass('un-hidden-kanban');
    }, 250);
}

function kanbanCardDropped(sender,ev) {
    ev.preventDefault();
    console.log(ev);

    var source = event.srcElement;
    var dest = event.target;
    var done = false;
    var depth = 0;
    while (!done) {
        if (!$(dest).hasClass('kanban-lane')) {
            dest = $(dest).parent()[0];
        } else {
            done = true;
        }
        depth++;
        if (depth > 10) { done = true; }
    }
    done = false;
    depth = 0;
    while (!done) {
        if (!$(source).hasClass('kanban-card')) {
            source = $(source).parent()[0];
        } else {
            done = true;
        }
        depth++;
        if (depth > 10) { done = true; }
    }
    var targetIndex = 0;
    if (depth < 10) {
        targetIndex = $('#' + $(source).attr('id')).parent().children().index($('#' + $(source).attr('id'))[0]);
    }
    kanbanCommand('move|' + $(lastKanBanDrag).attr('id') + '|' + $(dest).attr('id') + '|' + targetIndex);
    console.log('Dropped: ' + $(lastKanBanDrag).attr('id') + ' to ' + $(dest).attr('id') + ' at ' + $(source).attr('id') + ' at position:' + targetIndex);
}

function kanbanCardDraggedOver(sender,ev) {
    ev.preventDefault();
    //console.log('Dropped: ' + $(sender).attr('id'));
}

function kanbanCardUpdateLocation() {

}
var hasSetupKanbanResizer = false;
function initKanbanResizer() {
    if (hasSetupKanbanResizer == false) {
        console.log('setting up kanban');
        $(window).resize(function () {
            resizeKanban();
        });
        resizeKanban();
        hasSetupKanbanResizer = true;
    }
}


function kanbanCommand(command) {
    $('#kanban_comms').val(command);
    selectChange($('#kanban_comms')[0]);
}

function setupCarousels() {
    $('.carousel').carousel();
}

$(document).ready(function () { initKanbanResizer(); });

function getFormType(sender) {
    return $($(sender).closest('.form-cont')[0]).find('#form-type').val();
}


function getFormId(sender) {
    return $($(sender).closest('.form-cont')[0]).find('#form-id').val();
}
function sendFile(file, editor, welEditable) {
    showLoading();
    data = new FormData();
    data.append("file", file);
    //editor.insertImage(welEditable, url);

    var type = getFormType(editor);
    var id = getFormId(editor);

    $.ajax({
        data: data,
        type: 'POST',
        //xhr: function () {
            //var myXhr = $.ajaxSettings.xhr();
            //if (myXhr.upload) myXhr.upload.addEventListener('progress', progressHandlingFunction, false);
           // return myXhr;
       // },
        url: '/core/' + type + '/uploadphoto/' + id,
        cache: false,
        contentType: false,
        processData: false,
        error: function () { hideLoading(); },
        success: function (url) {
            $(editor).summernote('insertImage', url);
            hideLoading();
            $('.note-editable').find('img').each(function () {
                var html = $(this).attr('src');
                console.log(this);
                if (html.indexOf('data:image') != -1) {
                    $(this).remove();
                }
            });
        }
    });
}

var fullscreen = false;
function toggleFullscreenMainContent() {
    if (fullscreen == true) {
        stopFullScreen();
    } else {
        goFullScreen();
    }
    resizeKanban();
    fullscreen = !fullscreen;
}

function goFullScreen() {
    $('.main-content').addClass('fullscreen-container');
}

function stopFullScreen() {
    $('.main-content').removeClass('fullscreen-container');
}


function containerUploadCatchOld(url, selector, allowed) {
    
    var element = $(selector);
    if (element.length > 0) {
        console.log('setting up dropzone ' + selector);
        element = element[0];

        var g = "G_" + newguid();
        var hidden = "<div id='" + g + "' style='display:none;'></div>";
        $(element).append(hidden);
        var myDropzone = new Dropzone($('.main-content')[0], { // Make the whole body a dropzone
            url: url, // Set the url
            previewsContainer: "#" + g, // Define the container to display the previews
            clickable: "#" + g // Define the element that should be used as click trigger to select files.
        });

        myDropzone.on("queuecomplete", function (file) {
            hideLoading();
            $('#command-host').val('uploadedDetailsFile');
            selectChange($('#command-host')[0]);
        });

        myDropzone.on("addedfiles", function (file) {
            showLoading();
        });
    }
}

function containerUploadCatch(url, selector, allowed) {
    setTimeout(function () {
        var element = $(selector);
        if (element.length > 0) {
            console.log('setting up file drop ' + selector);

            $(selector).on("dragover", function (event) {
                event.preventDefault();
                $(this).addClass('dragging');
            });

            $(selector).on("dragleave", function (event) {
                event.preventDefault();
                $(this).removeClass('dragging');
            });

            $(selector).on("drop", function (event) {
                event.preventDefault();
                var e = event.originalEvent.dataTransfer.files;
                setTimeout(function () {
                    handleFileDrop(e, url);
                }, 100);

            });
        }
    }, 50)
}

function handleFileDrop(files, url) {
    handleFiles(files, url)
}
function handleFiles(files, url) {
    showLoading();
    setTimeout(function () {
        currentUploadUrl = url;
        $(files).each(function () {
            uploadFile(this, url);
        })
        $('#command-host').val('uploadedDetailsFile');
        selectChange($('#command-host')[0]);
        hideLoading();
    }, 50);
}

function uploadFile(file, url, returnFunc) {
    var xhr = new XMLHttpRequest()
    var formData = new FormData()
    xhr.open('POST', url, false)

    // Add following event listener
    xhr.upload.addEventListener("progress", function (e) {
        updateProgress(i, (e.loaded * 100.0 / e.total) || 100)
    })

    xhr.addEventListener('readystatechange', function (e) {
        if (xhr.readyState == 4 && xhr.status == 200) {
            // Done. Inform the user
        }
        else if (xhr.readyState == 4 && xhr.status != 200) {
            // Error. Inform the user
        }
    })

    formData.append('file', file)
    xhr.send(formData);
    if (returnFunc != null) {
        returnFunc(xhr.responseText);
    }
}








var lastDrag = null;

function initDraggables() {
    $('.drag-host').each(function () {
        var childClass = $(this).attr('data-child');
        var containerClass = $(this).attr('data-container');
        var parentClass = $(this).attr('data-parent');

        var dragged = "draggableDragged(this,event,'" + containerClass + "')";
        var ended = "draggableDragEnded(this,event,'" + containerClass + "')";
        var dropped = "draggableDropped(this,event,'" + parentClass + "', '" + childClass + "')";
        var over = "draggableDraggedOver(this,event)";

        $('.' + parentClass).each(function () {
            $(this).attr('ondragover', over);
        })
        $('.' + childClass).each(function () {
            $(this).attr('ondragover', over);
            $(this).attr('draggable', 'true');
            $(this).attr('ondragstart', dragged);
            $(this).attr('ondragend', ended);
            $(this).attr('ondrop', dropped);
        })
    });
}
var oldStyle = '';
function draggableDragged(sender, ev, containerClass) {
    oldStyle = $('.' + containerClass).attr('style');
    if (!oldStyle) { oldStyle = ''; }
    $('.'+containerClass).attr('style', 'overflow:auto;cursor: grab;');
    lastDrag = sender;
    console.log(ev);
    console.log('Dragged: ' + $(sender).attr('id'));
}

function draggableDragEnded(sender, ev, containerClass) {
    $('.' + containerClass).attr('style', oldStyle);
}

function draggableDropped(sender, ev, parentClass, childClass) {
    ev.preventDefault();
    console.log(ev);

    var source = event.srcElement;
    var dest = event.target;
    var done = false;
    var depth = 0;
    while (!done) {
        if (!$(dest).hasClass(parentClass)) {
            dest = $(dest).parent()[0];
        } else {
            done = true;
        }
        depth++;
        if (depth > 10) { done = true; }
    }
    done = false;
    depth = 0;
    while (!done) {
        if (!$(source).hasClass(childClass)) {
            source = $(source).parent()[0];
        } else {
            done = true;
        }
        depth++;
        if (depth > 10) { done = true; }
    }
    var targetIndex = 0;
    if (depth < 10) {
        targetIndex = $('#' + $(source).attr('id')).parent().children().index($('#' + $(source).attr('id'))[0]);
    }
    sendUtilityCommand('moved:' + $(lastDrag).attr('id') + '|' + $(dest).attr('id') + '|' + targetIndex);

    console.log('Dropped: ' + $(lastDrag).attr('id') + ' to ' + $(dest).attr('id') + ' at ' + $(source).attr('id') + ' at position:' + targetIndex);
}
function sendUtilityCommand(command) {
    $('#command-host').val(command);
    selectChange($('#command-host')[0]);
}
function draggableDraggedOver(sender, ev) {
    ev.preventDefault();
}




function resizeKanban() {
    $('.kanban').each(function () {
        var kanban = this;
        var top = $(kanban).offset().top;
        var height = $(window).height();
        var footer = 25;

        if ($('.fullscreen-container').length > 0) { footer = -20; }
        var newSize = height;
        newSize = newSize - top;
        newSize = newSize - footer;
        newSize = newSize - 50;

        var innerSize = newSize - 75;
        $(kanban).height(newSize);
        $(kanban).find('.items').each(function () {
            $(this).css('max-height', innerSize);
        });
    });
}

function getAvailableContentSize() {
    return $('.main-content').height() - 40;
}
var markerArea = null;

function initImageEditor(id, imageurl) {
    $('#image-editor').show();
        $('#image-editor').html('<img src="' + imageurl + '" style="width:auto;max-height:100%;" />');
    var target = $('#image-editor img')[0];
        markerArea = new markerjs2.MarkerArea(target);
        markerArea.addEventListener(
            "render", (event) => {
                target.src = event.dataUrl;
                // save the state of MarkerArea
                maState = event.state;
                //(event) => (target.src = event.dataUrl)
                showLoading();
                $('#image-editor').hide();
                sendUtilityCommand('edit-image::::' + id + "::::" + event.dataUrl);
        }

    );
    markerArea.renderAtNaturalSize = true;
    markerArea.renderImageType = 'image/jpeg';
    markerArea.renderImageQuality = 0.85;
    markerArea.addEventListener("beforeclose", (event) => {
        $('#image-editor').hide();
    });
        markerArea.show();
}

function modalDropdownFixer() {
    var derp = ''
    $(document).on('show.bs.dropdown', function () {
        var e = event.srcElement;
        var body = $(e).parents('.modal-body');
        if (body.length > 0) {
            var bodyHeight = $(body).height();
            console.log(bodyHeight + ' <' + $(document).height() * 0.5);
            derp = $(body).attr('style');
            if (bodyHeight < $(document).height() * 0.5) {
                console.log('show');
                $(body).attr('style', '');
            }
        }
    });

    $(document).on('hidden.bs.dropdown', function () {
        var e = event.srcElement;
        var body = $(e).parents('.modal-body');
        if (body.length > 0) {
            var bodyHeight = $(body).height();
            $(body).attr('style', derp);
            if (bodyHeight < $(document).height() * 0.5) {
                console.log('hide');
            }
        }
    });
}

modalDropdownFixer();

function setupGant() {
    $('.gant-menu').scroll(function () { alignGant(this); });
    $('.gant-data').scroll(function () { alignGant(this); });
    alignGant();
    $(window).resize(function () {
        resizeGant();
    });
}
function alignGant(sender) {
    var scroll = $(sender).scrollTop();
    var scrollL = $(sender).scrollLeft();   
    if ($(sender).hasClass('gant-data'))
    {
        $('.gant-menu')[0].scrollTop = (scroll);

        $('.gant-dates')[0].scrollLeft = (scrollL);
    } else {
        $('.gant-data')[0].scrollTop = (scroll);
    }


    resizeGant();
}

function resizeGant() {
    var top = $('.gantt-cont').offset().top;
    var footer = $('.site-footer').height();
    var size = $(window).height();
    
    var x = size - top;
    x = x - footer;
    x = x - 120;

    if (fullscreen == true) {
        x = $(window).height() ;
    }
    $('.gant-menu').height(x);
    $('.gant-data').height(x);
}


function scrollIntoView(id) {
    const element = document.getElementById(id);
    var num = parseInt($(element).attr('data-offset'));
    $('.gant-data').scrollLeft(num);

    $('.gant-data').scrollLeft(num);
}

function setVal(id, val) {
    $('#' + id).val(val);
}

function scrollGantt(offset) {
    $('.gant-data').scrollLeft(offset);
}

function reloadTheme(id) {
    $.get('/user/theme/' + id, function (data) {
        $('#theme-container').replaceWith(data);
    });
    return true;
}
function setupMentions(id, users) {
    var element = document.getElementById(id);
    if ($(element).attr('data-mentions') != 'true') {
        var m = new Mention({
            input: element,
            options: users
        })
        $('#' + id).keyup(function () {
            console.log(this);
            $('.tlc').val($(this).html()); selectChange($('.tlc')[0]);
        });
        $(element).attr('data-mentions','true');
    }
}

function createElementFromHTML(htmlString) {
    var div = document.createElement('div');
    div.innerHTML = htmlString.trim();

    // Change this to div.childNodes to support multiple top-level nodes.
    return div.firstChild;
}

document.onpaste = function (event) {
    var el = document.activeElement;
    var items = (event.clipboardData || event.originalEvent.clipboardData).items;
    console.log(JSON.stringify(items)); // will give you the mime types
    for (index in items) {
        var item = items[index];
        if (item.kind === 'file') {
            var blob = item.getAsFile();
            if (blob.type.startsWith('image')) {
                showLoading();
                uploadFile(blob, $(document.activeElement).attr('data-upload'), function (data) {
                    var d = JSON.parse(data);
                    $(el).append('<img src="' + d + '" />');
                    hideLoading();
                });
                
            }
            /*
            var reader = new FileReader();
            reader.onload = function (event) {
                if (event.target.result.startsWith('data:image')) {
                    console.log(event.target.result)
                }

            }; // data url!
            reader.readAsDataURL(blob);*/
            event.preventDefault();
        }
    }
   
}

document.onpaste = function (event) {
    var el = document.activeElement;
    if ($(el).hasClass('note-editable')) {
        return null;
    }
    var items = (event.clipboardData || event.originalEvent.clipboardData).items;
    if (items.length > 1) {
        return null;
    }
    console.log(JSON.stringify(items)); // will give you the mime types
    for (index in items) {
        var item = items[index];
        if (item.kind === 'file') {
            var blob = item.getAsFile();
            if (blob.size > 0) {
                if (blob.type.startsWith('image')) {
                    showLoading();
                    uploadFile(blob, $(document.activeElement).attr('data-upload'), function (data) {
                        var d = JSON.parse(data);
                        $(el).append('<img src="' + d + '" />');
                        hideLoading();
                    });

                }
                /*
                var reader = new FileReader();
                reader.onload = function (event) {
                    if (event.target.result.startsWith('data:image')) {
                        console.log(event.target.result)
                    }

                }; // data url!
                reader.readAsDataURL(blob);*/
                event.preventDefault();
            }
        }
    }

}