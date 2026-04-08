import { Component, ElementRef, HostListener, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterOutlet } from '@angular/router';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { RouterModule } from '@angular/router';
import { AccountService } from '../../services/account/account.service';
import { CandidateService } from '../../services/candidate/candidate.service';
import { NoitificationService } from '../../services/notification/noitification.service';

@Component({
  selector: 'app-main',
  standalone: true,
  imports: [CommonModule, RouterOutlet, MatSidenavModule, MatButtonModule, MatIconModule, RouterModule],
  templateUrl: './main.component.html',
  styleUrl: './main.component.css'
})
export class MainComponent implements OnInit{

  accountServ = inject(AccountService);
  candidateServ = inject(CandidateService);
  readonly notifiServ = inject(NoitificationService);

  constructor(private route: Router, private elRef: ElementRef) {}

  @HostListener('document:click', ['$event'])
  handleClick(event: MouseEvent): void {
    const clickedInsideSidenavTab = this.elRef.nativeElement.querySelector('.sideNav')?.contains(event.target);
    const drawer: HTMLDivElement = document.querySelector('.drawer') as HTMLDivElement;
    if (!clickedInsideSidenavTab && drawer.classList.contains('open')) {
      this.toggleDrawer();
    }
  }

  async ngOnInit(): Promise<void> {
    if(!await this.accountServ.loadAuthStatus()) {
      this.notifiServ.openSnackbar("Unable to permit you access to the site");
      this.accountServ.logout();
      return;
    }
  }

  toggleDrawer() {
    const drawer: HTMLDivElement = document.querySelector('.drawer') as HTMLDivElement;
    const tabs: HTMLUListElement = document.querySelector('.tabs') as HTMLUListElement;
    if (drawer && tabs) {
      drawer.classList.toggle('open');
      tabs.classList.toggle('show');
    }
  }

  changeTab(event: Event, tab: String) {
    const target = event.target as HTMLElement;
    this.route.navigateByUrl("/home-page/" + tab);

    const drawer: HTMLDivElement = document.querySelector('.drawer') as HTMLDivElement;
    const tabs: HTMLUListElement = document.querySelector('.tabs') as HTMLUListElement;
    if (drawer && tabs) {
      if (target.id !== "settings-icon" || drawer.classList.contains('open')) {
        drawer.classList.toggle('open');
        tabs.classList.toggle('show');
      }
    }
  }

  logout() {
    this.accountServ.logout();
    this.route.navigate(['']);
  }
}