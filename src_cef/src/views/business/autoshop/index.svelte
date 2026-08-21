<script>
    import { executeClient } from 'api/rage';
    import { translateText } from 'lang';
    import { format } from 'api/formatter';
    import './css/autoshop.css';
    import './fonts/style.css';
    import authInfo from './authInfo';
    const authColors = [
        "#fff",
        "#000",
        "#e60000",
        "#ff7300",
        "#4ae7e7",
        "#f0f000",
        "#00e600",
        "#00cdff",
        "#0000e6",
        "#be3ca5",
    ];
    let list = [];
    let select = -1;
    let colorId = 0;
    let isDonateAutoroom = false;
    let brandFilter = null;
    
   $: if (list.length && select === 0 && colorId === 0) {
    setColor(0); // Отправляем серверу выбор белого цвета
}


    

    function getBrand(modelName) {
        const info = authInfo[modelName];
        if (info && info.brand) return info.brand;
        return 'Default';
    }

    $: brandList = Array.from(new Set(list.map(item => getBrand(item.modelName))));
    $: filteredList = brandFilter
        ? list.filter(item => getBrand(item.modelName) === brandFilter)
        : list;

    window.authShop = {
        data: (value, isDonate = false) => {
            let returnList = [];
            let modelInfo;
            JSON.parse(value).forEach(value => {
                modelInfo = authInfo[value.modelName] || false;
                returnList = [
                    ...returnList, {
                        ...value,
                        speed: (!modelInfo || !modelInfo.maxSpeed) ? value.speed : modelInfo.maxSpeed,
                        boost: (!modelInfo || !modelInfo.acceleration) ? value.boost : modelInfo.acceleration,
                        seat: (!modelInfo || !modelInfo.seats) ? value.seat : modelInfo.seats,
                        invslots: (value.invslots !== undefined) ? value.invslots : 25,
                        desc: !modelInfo ? false : modelInfo.desc,
                    }
                ];
            });
            list = returnList;
            isDonateAutoroom = isDonate;
            select = list.length ? 0 : -1;
        }
    };

    const setItem = (index) => {
        if (!filteredList[index]) return;
        select = index;
        executeClient('auto', 'model', filteredList[index].index);
    };

    const setColor = (index) => {
        if (index === colorId) return;
        colorId = index;
        executeClient('auto', 'color', index);
    };

    const startTestDrive = (type) => {
        if (select === -1 || !filteredList[select]) return;
        executeClient('testDrive', type);
    };

    const buyAuto = (family = 1) => {
        if (select === -1 || !list[select]) return;
        executeClient('buyAuto', family);
    };

    const HandleKeyDown = (event) => {
          if (!filteredList.length) return;

    if (event.key === 'ArrowDown') {
        select = (select + 1) % filteredList.length;
        executeClient('auto', 'model', filteredList[select].index);
    } else if (event.key === 'ArrowUp') {
        select = (select - 1 + filteredList.length) % filteredList.length;
        executeClient('auto', 'model', filteredList[select].index);
    } else if (event.key === 'Escape') {
        executeClient('closeAuto');
    }
    };
</script>

<svelte:window on:keyup={HandleKeyDown} />

<div class="autoshop">
    <!-- ЛЕВАЯ ПАНЕЛЬ -->
    <div class="autoshop_left">
        <div class="title">{translateText('business', 'Автосалон')}</div>

        <!-- бренды колонками -->
        <div class="autoshop_left_marks">
            {#each Array(Math.ceil(brandList.length / 5)) as _, colIndex}
                <div class="brand-column">
                    {#each brandList.slice(colIndex * 5, colIndex * 5 + 5) as b}
                        <div
                            class="autoshop_left_marks_block {brandFilter === b ? 'active' : ''}"
                            on:click={() => brandFilter = b}
                            on:keydown={(e) => { if (e.key === 'Enter' || e.key === ' ') { brandFilter = b; } }}
                            tabindex="0"
                            role="button"
                        >
                            <img src={`images/brands/${b.toLowerCase()}.png`} alt={b}
                                 on:error={(e)=>{e.target.src=`images/brands/default.png`;}} />
                        </div>
                    {/each}
                </div>
            {/each}
        </div>

        <!-- список авто -->
        <div class="autoshop_left_models">
            <div class="autoshop_left_models_inner">
                {#each filteredList as value, index}
                    <div
                        class="autoshop_left_models_block {select === index ? 'active' : ''}"
                        on:click={() => setItem(index)}
                        on:keydown={(e) => { if (e.key === 'Enter' || e.key === ' ') { setItem(index); } }}
                        tabindex="0"
                        role="button"
                    >
                        <p>{authInfo[value.modelName]?.name || value.modelName}</p>
                        <span>{format("money", value.price)}{isDonateAutoroom ? 'RB' : '₽'}</span>
                    </div>
                {/each}
            </div>
        </div>
    </div>

<!-- ПРАВАЯ ПАНЕЛЬ -->
{#if select !== -1 && filteredList[select]}
<div class="autoshop_right" 
     on:mouseenter={() => executeClient("client.camera.toggled", false)} 
     on:mouseleave={() => executeClient("client.camera.toggled", true)}>

    <!-- Заголовок -->
    <div class="autoshop_right_header">
        <div class="autoshop_right_nameauto">
            {authInfo[filteredList[select].modelName]?.name || filteredList[select].modelName}
        </div>
        <span class="autoshop-racing logo" />
    </div>

    <!-- Описание -->
    {#if filteredList[select].desc}
    <div class="autoshop_right_description">
        <span>{authInfo[filteredList[select].modelName]?.name || filteredList[select].modelName} - </span>{filteredList[select].desc}
    </div>
    {/if}


    <!-- Характеристики -->
    <div class="autoshop_right_details">
        <div class="autoshop_right_detail_item">
            <span class="autoshop-money logo"></span>
            <p><b>Гос.стоимость:</b> {format("money", filteredList[select].gosPrice)}</p>
        </div>
        <div class="autoshop_right_detail_item">
            <span class="autoshop-speed logo"></span>
            <p><b>Макс.скорость:</b> {list[select].speed}</p>
        </div>
        <div class="autoshop_right_detail_item">
            <span class="autoshop-boost logo"/><p><b>{translateText('business', 'Разгон')}:</b> {list[select].boost}</p>
        </div>
        <div class="autoshop_right_detail_item">
            <span class="autoshop-seat logo"/>
            <p><b>Кол-во мест:</b> {filteredList[select].seat}</p>
        </div>
        <div class="autoshop_right_detail_item">
            <span class="autoshop-invslots logo"></span>
            <p><b>Багажных мест:</b> {filteredList[select].invslots}</p>
        </div>
    </div>

    <!-- Цвета -->
    <div class="autoshop_right_colors">
        <p>Цвет:</p>
        <div class="autoshop_right_colors_list">
            {#each authColors as value, index}
                <div class="autoshop_right_colors_list_cyl {colorId === index ? 'autoshop_right_colors_list_cyl_selected' : ''}"
                     style="background:{value}"
                     on:click={() => setColor(index)}
                     tabindex="0"
                     role="button">
                </div>
            {/each}
        </div>
    </div>

    <!-- Кнопки тест-драйв -->
    <div class="autoshop_right_btns">
        <div class="autoshop_right_btns_btn" on:click={() => startTestDrive(1)}>Тест-драйв (100₽)</div>
        <div class="autoshop_right_btns_btn" on:click={() => startTestDrive(2)}>Тест-драйв FT (300₽)</div>
    </div>
</div>
{/if}

<!-- Футер — кнопки покупки/выхода, снизу по центру -->
    {#if select !== -1 && filteredList[select]}
<div class="autoshop_footer" style="position: absolute; bottom: 30px; left: 50%; transform: translateX(-50%); display: flex; gap: 10px;">
    <div class="autoshop_right_footer_button" on:click={() => buyAuto(1)}>Купить за {isDonateAutoroom === true ? `${format("money", filteredList [select].price)}RB` : `${format("money", filteredList [select].price)}₽`}</div>
    <div class="autoshop_right_footer_button" on:click={() => buyAuto(2)}>Купить для семьи за {isDonateAutoroom === true ? `${format("money", filteredList [select].price)}RB` : `${format("money", filteredList [select].gosPrice)}₽`}</div>
</div>

    

{/if}
</div>




