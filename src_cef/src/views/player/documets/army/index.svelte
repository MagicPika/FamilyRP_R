<script>
	import { translateText } from 'lang'
  import Male from './../images/male.png'
	import Female from './../images/female.png'
	import ArmyLogo from './images/rf_icon.png' // герб ВС РФ
	import '../css/army.sass'
  
	export let gender;
	export let name;
	export let surname;
	export let rank;
	export let cardNO;

	const pad = (str, max = 6) => {
		str = str.toString();
		return str.length < max ? pad("0" + str, max) : str;
	}
</script>

<div class="card_army">
	<div class="red-strip"></div>

	<div class="right">
		<div class="img"></div>
	</div>

	<div class="content">
		<div class="ar1">
			<div class="title">Вооружённые Силы Российской Федерации</div>
			<img src={ArmyLogo} alt="Герб ВС РФ" />
		</div>

		<div class="ava">
			<img src={gender === "male" ? Male : Female} alt="avatar" />
			<div>ВЧ №25489</div>
			<div class="flag-rf"></div>

			<div class="label">
				<span>{translateText('player', 'Имя')}:</span>
				<span>{name} {surname}</span>
			</div>

			<div class="label">
				<span>{translateText('player', 'Должность')}:</span>
				<span>{rank}</span>
			</div>

			<div class="label">
				<span>№ Удостоверения:</span>
				<span>RF{pad(cardNO)}</span>
			</div>
		</div>
	</div>

	<p class="bottom-ar">
	ДАННОЕ УДОСТОВЕРЕНИЕ ПОДТВЕРЖДАЕТ ПРАВО НА ИСПОЛНЕНИЕ ОБЯЗАННОСТЕЙ СВОЕЙ ДОЛЖНОСТИ.
	</p>

	<div class="serial"></div>
</div>