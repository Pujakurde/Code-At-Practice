const products=[
    {title:"Cabbage", price: 20, id:1},
    {title:"Garlic", price: 30, id:2},
    {title:"Onion", price: 15, id:3}
] 

const listItems=products.map(product=>
<li key={product.id}>
    {product.title} - {product.price}</li>
);
return(
    <ul>{listItems}</ul>
);
