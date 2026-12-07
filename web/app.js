const products = [
{id:1,name:'Coca-Cola Original',category:'Bebidas',detail:'Bebida fría · 2 L',price:16,photo:'photo-1562952546-12992a813a51',badge:'Más pedido',stock:18},
{id:2,name:'Fanta Naranja',category:'Bebidas',detail:'Gaseosa · 2 L',price:15,photo:'photo-1664665239594-6164d65bba39',badge:'Nuevo',stock:12},
{id:3,name:'Agua mineral',category:'Bebidas',detail:'Sin gas · 2 L',price:7,photo:'photo-1548839140-29a749e1cf4d',stock:24},
{id:4,name:'Jugo natural de naranja',category:'Bebidas',detail:'Recién exprimido · 500 ml',price:14,photo:'photo-1613478223719-2ab802602423',badge:'Natural',stock:10},
{id:5,name:'Jugo de frutilla',category:'Bebidas',detail:'Pulpa natural · 500 ml',price:15,photo:'photo-1600271886742-f049cd451bba',stock:8},
{id:6,name:'Agua con gas',category:'Bebidas',detail:'Agua mineral · 1 L',price:8,photo:'photo-1559839914-17aae19cec71',stock:11},
{id:7,name:'Papas fritas clásicas',category:'Snacks',detail:'Saladas · 150 g',price:9.5,photo:'photo-1573080496219-bb080dd4f877',badge:'Favorito',stock:20},
{id:8,name:'Galletas con chispas',category:'Snacks',detail:'Paquete familiar · 200 g',price:12,photo:'photo-1499636136210-6f4ee915583e',stock:14},
{id:9,name:'Chocolate con leche',category:'Snacks',detail:'Barra · 100 g',price:8,photo:'photo-1511381939415-e44015466834',stock:16},
{id:10,name:'Maní tostado',category:'Snacks',detail:'Sin sal · 180 g',price:10,photo:'photo-1567892737950-30c4db37cd89',stock:9},
{id:11,name:'Palomitas de maíz',category:'Snacks',detail:'Para microondas · 90 g',price:7,photo:'photo-1578849278619-e73505e9610f',stock:17},
{id:12,name:'Arroz grano de oro',category:'Despensa',detail:'Largo · 1 kg',price:13.5,photo:'photo-1586201375761-83865001e31c',stock:26},
{id:13,name:'Fideo spaghetti',category:'Despensa',detail:'Pasta · 500 g',price:8,photo:'photo-1551462147-ff29053bfc14',stock:23},
{id:14,name:'Aceite vegetal',category:'Despensa',detail:'Girasol · 900 ml',price:19,photo:'photo-1474979266404-7eaacbcd87c5',stock:13},
{id:15,name:'Azúcar blanca',category:'Despensa',detail:'Bolsa · 1 kg',price:9,photo:'photo-1581441363689-1f3c3c414635',stock:28},
{id:16,name:'Harina de trigo',category:'Despensa',detail:'Sin preparar · 1 kg',price:9.5,photo:'photo-1627485937980-221c88ac04f9',stock:18},
{id:17,name:'Café molido',category:'Despensa',detail:'Tueste medio · 250 g',price:24,photo:'photo-1559525839-b184a4d698c7',stock:7},
{id:18,name:'Pan de molde',category:'Panadería',detail:'Blanco · 600 g',price:14,photo:'photo-1509440159596-0249088772ff',stock:8},
{id:19,name:'Croissant de mantequilla',category:'Panadería',detail:'Unidad · horneado hoy',price:7,photo:'photo-1555507036-ab1f4038808a',stock:12},
{id:20,name:'Leche entera',category:'Lácteos',detail:'Pasteurizada · 1 L',price:9,photo:'photo-1563636619-e9143da7973b',stock:18},
{id:21,name:'Queso mozzarella',category:'Lácteos',detail:'Para pizza · 400 g',price:32,photo:'photo-1486297678162-eb2a19b0a32d',stock:6},
{id:22,name:'Yogur de frutilla',category:'Lácteos',detail:'Cremoso · 1 L',price:17,photo:'photo-1488477181946-6428a0291777',stock:10},
{id:23,name:'Huevos de granja',category:'Lácteos',detail:'Maple pequeño · 12 u',price:18,photo:'photo-1518569656558-1f25e69d93d7',stock:9},
{id:24,name:'Manzana roja',category:'Frutas y verduras',detail:'Fresca · por kg',price:12,photo:'photo-1567306226416-28f0efdc88ce',stock:22},
{id:25,name:'Plátano de mesa',category:'Frutas y verduras',detail:'Fresco · por kg',price:11,photo:'photo-1571771894821-ce9b6c11b08e',stock:20},
{id:26,name:'Naranja de jugo',category:'Frutas y verduras',detail:'Fresca · por kg',price:10,photo:'photo-1547514701-42782101795e',stock:16},
{id:27,name:'Palta Hass',category:'Frutas y verduras',detail:'Unidad · madura',price:6.5,photo:'photo-1523049673857-eb18f1d7b578',stock:13},
{id:28,name:'Tomate',category:'Frutas y verduras',detail:'Fresco · por kg',price:9,photo:'photo-1546094096-0df4bcaaa337',stock:15},
{id:29,name:'Lechuga',category:'Frutas y verduras',detail:'Cabeza fresca · unidad',price:6,photo:'photo-1622206151226-18ca2c9ab4a1',stock:8},
{id:30,name:'Pizza pepperoni',category:'Comidas',detail:'Congelada · familiar',price:49,photo:'photo-1513104890138-7c749659a591',badge:'Lista para hornear',stock:5},
{id:31,name:'Hamburguesa clásica',category:'Comidas',detail:'Carne, queso y verduras',price:32,photo:'photo-1568901346375-23c9450c58cd',stock:7},
{id:32,name:'Pollo a la brasa',category:'Comidas',detail:'Medio pollo · guarnición',price:58,photo:'photo-1598103442097-8b74394b95c6',stock:4},
{id:33,name:'Helado de vainilla',category:'Congelados',detail:'Pote familiar · 1 L',price:26,photo:'photo-1501446529957-6226bd447c46',stock:6},
{id:34,name:'Detergente para ropa',category:'Hogar',detail:'Rinde 20 lavados · 1 kg',price:22,photo:'photo-1585421514738-01798e348b17',stock:10},
{id:35,name:'Papel higiénico',category:'Hogar',detail:'Doble hoja · 4 rollos',price:18,photo:'photo-1584556812952-905ffd0c611a',stock:14},
{id:36,name:'Comida para perro',category:'Mascotas',detail:'Sabor carne · 1 kg',price:29,photo:'photo-1589924691995-400dc9ecc119',stock:8}
].map(p=>({...p,image:`https://images.unsplash.com/${p.photo}?auto=format&fit=crop&w=720&q=82`}));
const money = n => `Bs ${Number(n).toFixed(2).replace('.', ',')}`;
const get = key => { try { return JSON.parse(localStorage.getItem(key)) || []; } catch { return []; } };
let cart = get('nexcode-cart'), activeCategory = 'Todos', query = '';
const $ = id => document.getElementById(id);
function renderProducts(){
 const list=products.filter(p=>(activeCategory==='Todos'||p.category===activeCategory)&&(p.name.toLowerCase().includes(query)||p.detail.toLowerCase().includes(query)));
 $('products').innerHTML=list.map(p=>`<article class="product-card"><div class="product-photo"><img loading="lazy" src="${p.image}" alt="${p.name}" onerror="this.src='https://images.unsplash.com/photo-1542838132-92c53300491e?auto=format&fit=crop&w=720&q=80'"><span class="stock-pill">${p.stock>0?'Disponible':'Agotado'}</span>${p.badge?`<span class="badge">${p.badge}</span>`:''}<button class="quick-add" data-add="${p.id}" aria-label="Agregar ${p.name}" ${p.stock<1?'disabled':''}>+</button></div><div class="product-info"><small>${p.category} · ${p.detail}</small><h3>${p.name}</h3><div class="product-buy"><b>${money(p.price)}</b><span>${p.stock} disponibles</span></div></div></article>`).join('');
 $('empty').classList.toggle('hidden',list.length>0);$('resultsLabel').textContent=query?`${list.length} resultados`:activeCategory==='Todos'?'36 productos para elegir':`${list.length} productos · ${activeCategory}`;
}
function updateCart(){
 localStorage.setItem('nexcode-cart',JSON.stringify(cart));const count=cart.reduce((a,x)=>a+x.qty,0);$('cartCount').textContent=count;$('drawerCount').textContent=`(${count})`;
 $('cartItems').innerHTML=cart.map(x=>{const p=products.find(y=>y.id===x.id);return `<div class="cart-row"><img class="mini-product" src="${p.image}" alt=""><div class="cart-product"><b>${p.name}</b><small>${money(p.price)} · ${p.detail}</small><div class="quantity"><button data-qty="${p.id}" data-step="-1">−</button><span>${x.qty}</span><button data-qty="${p.id}" data-step="1">+</button></div></div><b class="line-total">${money(p.price*x.qty)}</b></div>`}).join('');
 const total=cart.reduce((a,x)=>a+products.find(p=>p.id===x.id).price*x.qty,0);$('subtotal').textContent=money(total);$('checkoutTotal').textContent=money(total);$('cartEmpty').classList.toggle('hidden',count>0);$('cartBottom').classList.toggle('hidden',count===0);
}
function add(id){const item=cart.find(x=>x.id===id);item?item.qty++:cart.push({id,qty:1});updateCart();toast('Agregado a tu bolsa');}
function showDrawer(){$('scrim').classList.add('visible');$('cartDrawer').classList.add('open');$('cartDrawer').setAttribute('aria-hidden','false');}
function hideAll(){$('scrim').classList.remove('visible');$('cartDrawer').classList.remove('open');$('cartDrawer').setAttribute('aria-hidden','true');$('checkoutModal').classList.remove('visible');$('trackingModal').classList.remove('visible');}
function toast(message){$('toast').textContent=message;$('toast').classList.add('visible');setTimeout(()=>$('toast').classList.remove('visible'),2200);}
function openTracking(){hideAll();const orders=get('nexcode-orders');$('trackingIntro').textContent=orders.length?`Tienes ${orders.length} pedido${orders.length===1?'':'s'} registrado${orders.length===1?'':'s'} en este navegador.`:'Todavía no tienes pedidos. Cuando realices uno, podrás seguirlo aquí.';$('trackingList').innerHTML=orders.slice().reverse().map(o=>`<div class="order-card"><div class="order-top"><b>Pedido ${o.code}</b><span>${new Date(o.date).toLocaleDateString('es-BO')}</span></div><div class="order-status"><i></i><div><b>${o.status}</b><small>Estamos coordinando tu entrega a ${o.zone}</small></div></div><div class="order-products">${o.items.map(i=>`${i.qty} × ${products.find(p=>p.id===i.id)?.name??'Producto'}`).join(' · ')}</div><div class="order-top"><span>Total</span><b>${money(o.total)}</b></div></div>`).join('');$('trackingModal').classList.add('visible');}
document.addEventListener('click',e=>{const addBtn=e.target.closest('[data-add]');if(addBtn)add(Number(addBtn.dataset.add));const qty=e.target.closest('[data-qty]');if(qty){const item=cart.find(x=>x.id===Number(qty.dataset.qty));if(!item)return;item.qty+=Number(qty.dataset.step);cart=cart.filter(x=>x.qty>0);updateCart();}const cat=e.target.closest('[data-category]');if(cat){activeCategory=cat.dataset.category;document.querySelectorAll('.category').forEach(x=>x.classList.toggle('active',x===cat));renderProducts();}const close=e.target.closest('[data-close]');if(close){if(close.dataset.close==='cart')hideAll();else $('checkoutModal').classList.remove('visible');}});
$('search').addEventListener('input',e=>{query=e.target.value.trim().toLowerCase();renderProducts();});$('cartBtn').addEventListener('click',showDrawer);$('ordersBtn').addEventListener('click',openTracking);$('scrim').addEventListener('click',hideAll);$('checkoutBtn').addEventListener('click',()=>{hideAll();$('checkoutModal').classList.add('visible');});$('allLink').addEventListener('click',()=>{activeCategory='Todos';document.querySelectorAll('.category').forEach(x=>x.classList.toggle('active',x.dataset.category==='Todos'));renderProducts();});document.querySelectorAll('.modal-close').forEach(b=>b.addEventListener('click',hideAll));document.querySelectorAll('.modal').forEach(m=>m.addEventListener('click',e=>{if(e.target===m)hideAll();}));document.addEventListener('keydown',e=>{if(e.key==='Escape')hideAll();if((e.metaKey||e.ctrlKey)&&e.key.toLowerCase()==='k'){e.preventDefault();$('search').focus();}});
$('checkoutForm').addEventListener('submit',e=>{e.preventDefault();if(cart.length===0)return;const data=Object.fromEntries(new FormData(e.currentTarget));const total=cart.reduce((a,x)=>a+products.find(p=>p.id===x.id).price*x.qty,0);const orders=get('nexcode-orders');orders.push({code:`NC-${Date.now().toString().slice(-6)}`,name:data.name,phone:data.phone,address:data.address,zone:data.zone,note:data.note,total,items:cart,date:new Date().toISOString(),status:'Pedido recibido'});localStorage.setItem('nexcode-orders',JSON.stringify(orders));cart=[];updateCart();e.currentTarget.reset();hideAll();openTracking();});
renderProducts();updateCart();

