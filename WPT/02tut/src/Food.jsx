function Header(){
    const food1="Orange";
    const food2="Banana";
    
    return(
        <ul>
            <li>Apple</li>
            <li>Upper case: {food1.toUpperCase()}</li>
            <li>Lower case: {food2.toLowerCase()}</li>
        </ul>

    );
}
export default Header;