import { Routes } from "@angular/router";
import { MainComponent } from "./main.component";
import { CandidateComponent } from "./candidate/candidate.component";
import { SearchComponent } from "./search/search.component";
import { UpdateComponent } from "./search/update/update.component";
import { UsersComponent } from "./users/users.component";
import { AccountSettingsComponent } from "./account-settings/account-settings.component";

export const HOMEPAGE_ROUTES: Routes = [{
    path: '',
    component: MainComponent,
    children: [
        { 
            path: '',
            pathMatch: 'full',
            redirectTo: 'candidate'
        },
        { 
            path: 'candidate',
            title: 'Candidate',
            component: CandidateComponent
        },
        {
            path: 'search',
            title: 'Search',
            component: SearchComponent
        },
        {
            path: 'search/update',
            title: 'Update',
            component: UpdateComponent
        },
        { 
            path: 'users',
            title: 'User Controls',
            component: UsersComponent
        },
        { 
            path: 'account-settings',
            title: 'Account Settings',
            component: AccountSettingsComponent
        }
    ]
}];