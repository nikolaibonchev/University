import page from "//unpkg.com/page/page.mjs";
import {initNavigation, subNavigation} from "./partials/navigation.js";
import progressionView from "./views/progression.js";
import myWorkoutView from "./views/myWorkout.js";

initNavigation();

page('/', () => page.redirect('/progression'));
page('/progression', () => {subNavigation(false); progressionView();});
page('/myworkout/workout', () => {subNavigation(true); myWorkoutView();});
//page('*', notfound); // Register catch-all (404)
page.start();