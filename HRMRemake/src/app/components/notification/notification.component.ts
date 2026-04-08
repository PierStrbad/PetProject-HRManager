import { Component, OnInit } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { NoitificationService } from '../../services/notification/noitification.service';

@Component({
  selector: 'app-notification',
  standalone: true,
  imports: [MatIconModule],
  templateUrl: './notification.component.html',
  styleUrl: './notification.component.css'
})
export class NotificationComponent implements OnInit{
  message: string = "";

  constructor(public notifiServ: NoitificationService) {}

  ngOnInit(): void {
    this.message = this.notifiServ.getMessage();
  }

  closeNotification() {
    
  }
}
