import { html, render } from 'https://unpkg.com/lit-html?module';

const progressionTemplate = () => html `
    <section class="section-split" aria-label="Week Progress">
      <div class="week-main">
        <h1 class="section-title">Week {N} - progress</h1>

        <div class="progress-bar-track" role="progressbar" aria-valuenow="3" aria-valuemin="0" aria-valuemax="4">
          <div class="progress-bar-fill">
            <p class="progress-bar-text">3 of 4 workouts</p>
          </div>
        </div>
      </div>

      <div class="weeks-badge">
        <div class="star-bg">
          <img src="/assets/icons/star.svg"/>
        </div>
        <div class="star-content">
          <p class="star-number">N</p>
          <p class="star-label">WEEKS</p>
        </div>
      </div>
    </section>

    <section aria-label="Exercises Progress">
      <h1 class="section-title">Exercises - progress</h1>
      
      <div class="card-grid">
      <article class="card">
        <h2 class="card-header">Pull-ups</h2>
        <div class="card-body">
          <p class="stat-primary">+15 reps</p>
          <p class="stat-secondary">+1kg</p>
        </div>
        <footer class="card-footer card-footer--lime">
          <p>ORM: 12 (↑2)</p>
        </footer>
      </article>

      <article class="card">
        <h2 class="card-header">Push-ups</h2>
        <div class="card-body">
          <p class="stat-primary">+15 reps</p>
          <p class="stat-secondary">+1kg</p>
        </div>
      </article>

      </div>
    </section>
`;

export default function progressionView () {
  const root = document.querySelector('main');
  render(progressionTemplate(), root);
}