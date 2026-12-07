const products = [
 {id:1,name:'Coca-Cola Original',category:'Bebidas',detail:'Bebida · 2 L',price:16,emoji:'🥤',color:'coral',badge:'Más pedido'},
 {id:2,name:'Papas fritas clásicas',category:'Snacks',detail:'Snack · 150 g',price:9.5,emoji:'🍟',color:'yellow',badge:'Favorito'},
 {id:3,name:'Agua mineral',category:'Bebidas',detail:'Bebida · 2 L',price:7,emoji:'💧',color:'blue'},
 {id:4,name:'Galletas de chocolate',category:'Snacks',detail:'Snack · Paquete',price:12,emoji:'🍪',color:'brown'},
 {id:5,name:'Leche entera',category:'Frescos',detail:'Frescos · 1 L',price:9,emoji:'🥛',color:'cream'},
 {id:6,name:'Pan de molde',category:'Despensa',detail:'Despensa · 600 g',price:14,emoji:'🍞',color:'orange'},
 {id:7,name:'Plátano de mesa',category:'Frescos',detail:'Frescos · 1 kg',price:11,emoji:'🍌',color:'yellow'},
 {id:8,name:'Arroz grano de oro',category:'Despensa',detail:'Despensa · 1 kg',price:13.5,emoji:'🍚',color:'cream'},
 {id:9,name:'Jugo de naranja',category:'Bebidas',detail:'Bebida · 1 L',price:12,emoji:'🧃',color:'orange',badge:'Natural'},
 {id:10,name:'Chocolate con leche',category:'Snacks',detail:'Snacks · 100 g',price:8,emoji:'🍫',color:'brown'},
 {id:11,name:'Aguacate fresco',category:'Frescos',detail:'Frescos · Unidad',price:6.5,emoji:'🥑',color:'green'},
 {id:12,name:'Detergente multiuso',category:'Hogar',detail:'Hogar · 1 kg',price:22,emoji:'🧼',color:'blue'}
];
const money = n => `Bs ${Number(n).toFixed(2).replace('.', ',')}`;
const get = key => { try { return JSON.parse(localStorage.getItem(key)) || []; } catch { return []; } };
let cart = get('nexcode-cart'), activeCategory = 'Todos', query = '';
const $ = id => document.getElementById(id);
function renderProducts(){
 const list=products.filter(p=>(activeCategory==='Todos'||p.category===activeCategory)&&(p.name.toLowerCase().includes(query)||p.detail.toLowerCase().includes(query)));
 $('products').innerHTML=list.map(p=>`<article class="product-card"><div class="product-photo ${p.color}">${p.badge?`<span class="badge">${p.badge}</span>`:''}<span class="product-emoji">${p.emoji}</span><button class="quick-add" data-add="${p.id}" aria-label="Agregar ${p.name}">+</button></div><div class="product-info"><small>${p.detail}</small><h3>${p.name}</h3><div class="product-buy"><b>${money(p.price)}</b><span>por unidad</span></div></div></article>`).join('');
 $('empty').classList.toggle('hidden',list.length>0); $('resultsLabel').textContent=query?`${list.length} resultado${list.length===1?'':'s'}`:activeCategory==='Todos'?'Lo más pedido':activeCategory;
}
function updateCart(){
 localStorage.setItem('nexcode-cart',JSON.stringify(cart)); const count=cart.reduce((a,x)=>a+x.qty,0); $('cartCount').textContent=count; $('drawerCount').textContent=`(${count})`;
 $('cartItems').innerHTML=cart.map(x=>{const p=products.find(y=>y.id===x.id);return `<div class="cart-row"><div class="mini-product ${p.color}">${p.emoji}</div><div class="cart-product"><b>${p.name}</b><small>${money(p.price)} · ${p.detail}</small><div class="quantity"><button data-qty="${p.id}" data-step="-1">−</button><span>${x.qty}</span><button data-qty="${p.id}" data-step="1">+</button></div></div><b class="line-total">${money(p.price*x.qty)}</b></div>`}).join('');
 const total=cart.reduce((a,x)=>a+products.find(p=>p.id===x.id).price*x.qty,0);$('subtotal').textContent=money(total);$('checkoutTotal').textContent=money(total);
 $('cartEmpty').classList.toggle('hidden',count>0);$('cartBottom').classList.toggle('hidden',count===0);
}
function add(id){const item=cart.find(x=>x.id===id);item?item.qty++:cart.push({id,qty:1});updateCart();toast('Agregado a tu bolsa');}
function showDrawer(){ $('scrim').classList.add('visible');$('cartDrawer').classList.add('open');$('cartDrawer').setAttribute('aria-hidden','false'); }
function hideAll(){ $('scrim').classList.remove('visible');$('cartDrawer').classList.remove('open');$('cartDrawer').setAttribute('aria-hidden','true');$('checkoutModal').classList.remove('visible');$('trackingModal').classList.remove('visible'); }
function toast(message){$('toast').textContent=message;$('toast').classList.add('visible');setTimeout(()=>$('toast').classList.remove('visible'),2200);}
function openTracking(){hideAll();const orders=get('nexcode-orders');$('trackingIntro').textContent=orders.length?`Tienes ${orders.length} pedido${orders.length===1?'':'s'} registrado${orders.length===1?'':'s'} en este navegador.`:'Todavía no tienes pedidos. Cuando realices uno, podrás seguirlo aquí.';$('trackingList').innerHTML=orders.slice().reverse().map(o=>`<div class="order-card"><div class="order-top"><b>Pedido ${o.code}</b><span>${new Date(o.date).toLocaleDateString('es-BO')}</span></div><div class="order-status"><i></i><div><b>${o.status}</b><small>Estamos coordinando tu entrega a ${o.zone}</small></div></div><div class="order-products">${o.items.map(i=>`${i.qty} × ${products.find(p=>p.id===i.id).name}`).join(' · ')}</div><div class="order-top"><span>Total</span><b>${money(o.total)}</b></div></div>`).join('');$('trackingModal').classList.add('visible');}
document.addEventListener('click',e=>{const addBtn=e.target.closest('[data-add]');if(addBtn)add(Number(addBtn.dataset.add));const qty=e.target.closest('[data-qty]');if(qty){const item=cart.find(x=>x.id===Number(qty.dataset.qty));item.qty+=Number(qty.dataset.step);cart=cart.filter(x=>x.qty>0);updateCart();}const cat=e.target.closest('[data-category]');if(cat){activeCategory=cat.dataset.category;document.querySelectorAll('.category').forEach(x=>x.classList.toggle('active',x===cat));renderProducts();}const close=e.target.closest('[data-close]');if(close){if(close.dataset.close==='cart')hideAll();else $('checkoutModal').classList.remove('visible');}});
$('search').addEventListener('input',e=>{query=e.target.value.trim().toLowerCase();renderProducts();});$('cartBtn').addEventListener('click',showDrawer);$('ordersBtn').addEventListener('click',openTracking);$('scrim').addEventListener('click',hideAll);$('checkoutBtn').addEventListener('click',()=>{hideAll();$('checkoutModal').classList.add('visible');});$('allLink').addEventListener('click',()=>{activeCategory='Todos';document.querySelectorAll('.category').forEach(x=>x.classList.toggle('active',x.dataset.category==='Todos'));renderProducts();});document.querySelector('.modal-close')?.addEventListener('click',()=>hideAll());document.querySelectorAll('.modal').forEach(m=>m.addEventListener('click',e=>{if(e.target===m)hideAll();}));document.addEventListener('keydown',e=>{if(e.key==='Escape')hideAll();if((e.metaKey||e.ctrlKey)&&e.key.toLowerCase()==='k'){e.preventDefault();$('search').focus();}});
$('checkoutForm').addEventListener('submit',e=>{e.preventDefault();const data=Object.fromEntries(new FormData(e.currentTarget));const total=cart.reduce((a,x)=>a+products.find(p=>p.id===x.id).price*x.qty,0);const orders=get('nexcode-orders');orders.push({code:`NC-${Date.now().toString().slice(-6)}`,name:data.name,phone:data.phone,address:data.address,zone:data.zone,note:data.note,total,items:cart,date:new Date().toISOString(),status:'Pedido recibido'});localStorage.setItem('nexcode-orders',JSON.stringify(orders));cart=[];updateCart();e.currentTarget.reset();hideAll();openTracking();});
renderProducts();updateCart();


