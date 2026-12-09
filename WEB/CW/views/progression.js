import { html, render } from 'https://unpkg.com/lit-html?module';

const progressionTemplate = (item) => html `
    <section class="section-split" aria-label="Week Progress">
      <div class="week-main">
        <h1 class="section-title">Week ${item.week} - progress</h1>

        <div class="progress-bar-track" role="progressbar" aria-valuenow="${item.summary.trainedDaysCount}" aria-valuemin="0" aria-valuemax="${item.summary.targetTrainingDays}">
          <div class="progress-bar-fill">
            <p class="progress-bar-text">${item.summary.trainedDaysCount} of ${item.summary.targetTrainingDays} workouts</p>
          </div>
        </div>
      </div>

      <div class="weeks-badge">
        <div class="star-bg">
          <img src="/assets/icons/star.svg"/>
        </div>
        <div class="star-content">
          <p class="star-number">${item.week}</p>
          <p class="star-label">WEEKS</p>
        </div>
      </div>
    </section>

    <section aria-label="Exercises Progress">
      <h1 class="section-title">Exercises - progress</h1>
      <div class="card-grid">
    ${
      Object.values(item.days).map(day => {
        if(day.isDayCompleted){
          return Object.values(day.exercises).map(ex => html `
            <article class="card">
              <h2 class="card-header">${ex.name}</h2>
              <div class="card-body">
                <p class="stat-primary">${ex.moreCount >= 0? `+${ex.moreCount}`: `${ex.moreCount}`} reps</p>
              </div>
            </article>  
          `)
        }

        return '';
      })
    }
      </div>
    </section>
`;

export default function progressionView (data) {
  const root = document.querySelector('main');
  render(progressionTemplate(data), root);
};