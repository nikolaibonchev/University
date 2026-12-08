import { html, render } from 'https://unpkg.com/lit-html?module';
import { data } from '../utility/data.js';

const myWorkoutTemplate = (item) => html `
<section aria-label="Today's workout">

  <h1 class="section-title">Today's workout: ${item.workoutName}</h1>

  <div class="card-grid card-grid--row">
    ${Object.values(item.exercises).map(ex => html `
      <article @click=${onClick} class="card card--pill">
        <h2 class="card-header">${ex.name}</h2>
      </article>
    `)}
  </div>
</section>
`;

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
                <button type="button" class=".btn--full">ADD</button>
              </footer>
              </article>
      `)}
      </div>
    </section>
`;

const doExerciseTemplate = (item) => html `
<section class="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="modal-title">
  <article class="panel panel--modal">
    <h2 id="modal-title" class="panel-header">${item.name}</h2>

    <table class="series-table">
      <thead>
        <tr>
          <th scope="col">Serie</th>
          <th scope="col">Count</th>
        </tr>
      </thead>
      <tbody>
        <tr>
          <td>1</td>
          <td>
            <div class="counter">
              <button type="button" class="btn--square" aria-label="Decrease">−</button>
                <p class="counter-value">${item.sets.set_1.actualReps}</p>
              <button type="button" class="btn--square" aria-label="Increase">+</button>
            </div>
          </td>
        </tr>
        <tr>
          <td>2</td>
          <td>
            <div class="counter">
              <button type="button" class="btn--square" aria-label="Decrease">−</button>
                <p class="counter-value">${item.sets.set_2.actualReps}</p>
              <button type="button" class="btn--square" aria-label="Increase">+</button>
            </div>
          </td>
        </tr>
        <tr>
          <td>3</td>
          <td>
            <div class="counter">
              <button type="button" class="btn--square" aria-label="Decrease">−</button>
                <p class="counter-value">${item.sets.set_3.actualReps}</p>
              <button type="button" class="btn--square" aria-label="Increase">+</button>
            </div>
          </td>
        </tr>
      </tbody>
    </table>
  </article>

  <button type="button" class="btn--lg">DONE</button>
</section>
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

function onClick (e){
  const exName = e.target.textContent;
  const root = document.querySelector('section');
  const day = localStorage.getItem("day");

  let exs = data.days[day].exercises;
  let ex = {};
  Object.values(exs).forEach(element => {
    if(element.name == exName) ex = element;
  });
  console.log(ex);
  render(doExerciseTemplate(ex), root);
}

const workoutOtherTemplate = () => html `
<section aria-label="Other Workouts">
      <h1 class="section-title">Other Workouts</h1>
    </section>
`;

export function myWorkoutView (day) {
  const root = document.querySelector('main');
  render(myWorkoutTemplate(day), root);
}

export function editWorkoutView (data){
  const root = document.querySelector('main');
  render(workoutEditTemplate(data), root);
}

export function otherWorkoutView () {
  const root = document.querySelector('main');
  render(workoutOtherTemplate(), root);
}