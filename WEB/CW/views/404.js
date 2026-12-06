import { html, render } from 'https://unpkg.com/lit-html?module';

const page404Template = () => html `
    <div>
      <h1>${"404\nNot Found"}</h1>
    </div>
`;

export default function page404View (){
    const root = document.querySelector('main');
      render(page404Template(), root);
}