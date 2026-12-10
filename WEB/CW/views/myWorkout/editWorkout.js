import { html, render } from 'https://unpkg.com/lit-html?module';
import { exercisesList, data, addExercise } from '../../utility/data.js';
import page from "//unpkg.com/page/page.mjs";

const workoutEditTemplate = (item) => html `
<section aria-label="Edit Workout">
      <h1 class="section-title">Edit Workout</h1>
      <div class="panel-grid">
      ${Object.entries(item.days).map(([day, value]) => html `
            <article class="panel">
              <h2 class="panel-header">${day}</h2>
              <div class="panel-body">
                    ${populateEditDays(value)}
              </div>
              <footer class="panel-footer">
                <button @click=${(e) => addEx(e, day)} type="button" class=".btn--full">ADD</button>
              </footer>
              </article>
      `)}
      </div>
    </section>
`;

const addExerciseTemplate = (item, day) => html `
<section class="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="modal-title">
        <article  class="panel panel--modal">
          <h2 id="modal-title" class="panel-header">Add Exercise</h2>
          <div id="exList" class="panel-body">
            <input @input=${(e)=>search(e)} id"exSearch" class="textField" type="text" placeholder="search">
            ${Object.entries(item).map(([key, ex]) => html `
              <article @click=${(e)=>onChoose(e, ex, day)} id="${key}" name="exercises" class="card card--pill">
                <h2 class="card-header">${ex.name}</h2>
              </article>
              `)}
          </div>
        </article>
        <button id="popupBtn" type="button" class="btn--lg">CANCEL</button>
      </section>
`;

const selectedExerciseTemplate = (ex) => html`
  <article class="card card--pill">
    <h2 class="card-header">${ex.name}</h2>

    <label for="reps">Target reps:</label>
    <input id="reps" class="textField" type="text" onInput="this.value = this.value.replace(/[^0-9]/g, '')"/>

  </article>
`;

function populateEditDays (day){
  return Object.values(day.exercises).map(ex => html `
          <article class="card card--compact">
            <h3 class="card-header">${ex.name}</h3>
            <div class="card-body">
              <p>SETS</p>
            </div>
          </article>
    `)
}

function onChoose (e, ex, day){
  const root = document.querySelector("#exList");
  const rootPopup = document.querySelector("#popup");
  root.innerHTML = '';
  
  render(selectedExerciseTemplate(ex), root);
  
  let reps = Number(document.querySelector("#reps").value);
  
  let popupBtn = document.querySelector("#popupBtn");
  popupBtn.textContent = "ADD";
  popupBtn.addEventListener("click", (e)=>{

    let cloneEx = JSON.parse(JSON.stringify(ex));
    for (let set in cloneEx.sets){
      cloneEx.sets[set].targetReps = reps;
    }

    addExercise(cloneEx, day);
    render(html ``, rootPopup);
    page.redirect('/myworkout/edit');
  })

}

function addEx(e, day) {
  const root = document.querySelector('#popup');
  render(addExerciseTemplate(exercisesList, day), root);

  let popupBtn = document.querySelector("#popupBtn");
  popupBtn.addEventListener('click', (e)=>{
    render(html ``, root);
  })
}

export function editWorkoutView (data){
  const root = document.querySelector('main');
  render(workoutEditTemplate(data), root);
}

function search(e){
  let input = e.target.value.toLowerCase();

  let articles = document.querySelectorAll('article[name="exercises"]');
  articles.forEach(article => {article.style.display = 'none';});

  articles.forEach(article => {
    let exName = article.children[0].textContent.toLowerCase();
    exName.includes(input)? article.style.display = '': article.style.display = 'none';
  })
}