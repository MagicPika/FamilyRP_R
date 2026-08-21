var numberChanger = new Vue({
  el: '#app',
  data: {
    active: true,
    number: null,
    style: 0,
    price: 5000,
    typesmoney: ["Наличные", "Карта"],
    typesindex: 0,
    showtypes: false,
    btns: Array(30).fill(false),
  },
  mounted: function() {
    document.addEventListener('keyup', this.keyUp);
    document.addEventListener('keydown', this.keyDown);
  },
  methods: {
    keyDown: function(event) {
      if (event.keyCode === 27) this.pressButton(document.querySelector('.btnesc'), true);
    },
    keyUp: function(event) {
      if (event.keyCode === 27) this.pressButton(document.querySelector('.btnesc'), false);
      if (event.keyCode === 27) this.exit();
    },
    pressButton: function(pressButtonContainer, pressed) {
      if (!pressButtonContainer) return;
      let className = 'active';
      if (pressed) pressButtonContainer.classList.add(className);
      else pressButtonContainer.classList.remove(className);
    },
    gostyle: function(index) {
      this.style = index;
      this.number = null;
    },
    showtypess: function() {
      this.showtypes = !this.showtypes;
    },
    clickbtn: function(a) {
      this.typesindex = a;
      this.showtypes = false;
    },
    take: function() {
      if (this.number == null) return;
      mp.trigger("client::buynumbers", this.number.toUpperCase());
    },
    gen: function() {
      mp.trigger("client::randomvehnum", this.typesindex);
    },
    exit: function() {
      this.number = null;
      mp.trigger('closeChangeNumber');
    }
  }
});
