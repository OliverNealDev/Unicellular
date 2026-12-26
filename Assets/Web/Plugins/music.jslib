// Each song is fetched when it's played, so nobody waits for the music before the game can start.
mergeInto(LibraryManager.library, {
  $Song: { el: null, on: false, go: function () { if (Song.on && Song.el.paused && !Song.el.ended) Song.el.play().catch(function () {}); } },
  SongPlay__deps: ["$Song"],
  SongPlay: function (url) {
    if (!Song.el) {
      Song.el = new Audio();
      // Quiet when the phone's own switch says so, and alongside whatever the player is already listening to.
      if (navigator.audioSession) try { navigator.audioSession.type = "ambient"; } catch (e) {}
      // A browser won't start a sound until it's been touched.
      ["pointerup", "touchend", "keydown"].forEach(function (n) { addEventListener(n, Song.go, true); });
    }
    Song.el.src = UTF8ToString(url); Song.on = true; Song.go();
  },
  SongSet__deps: ["$Song"],
  SongSet: function (volume, on) {
    if (!Song.el) return;
    Song.el.volume = Math.max(0, Math.min(1, volume)); Song.el.muted = volume < .001;   // an iPhone only listens to the second
    if (!!on === Song.on) return;
    Song.on = !!on; if (on) Song.go(); else Song.el.pause();
  },
  SongOver__deps: ["$Song"],
  SongOver: function () { return !Song.el || Song.el.ended || Song.el.error ? 1 : 0; },
});
