import { html, render } from 'https://unpkg.com/lit-html?module';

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
                <button @click=${(e) => addEx(e)} type="button" class=".btn--full">ADD</button>
              </footer>
              </article>
      `)}
      </div>
    </section>
`;

const addExerciseTemplate = () => html `
<section class="modal-overlay" role="dialog" aria-modal="true" aria-labelledby="modal-title">
        <article class="panel panel--modal">
          <h2 id="modal-title" class="panel-header">Add Exercise</h2>
          <div class="panel-body">
            <input class="textField" type="text" placeholder="search">
          </div>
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

function addEx(e) {
    const root = document.querySelector('#popup');
    render(addExerciseTemplate(), root);
}

export function editWorkoutView (data){
  const root = document.querySelector('main');
  render(workoutEditTemplate(data), root);
}