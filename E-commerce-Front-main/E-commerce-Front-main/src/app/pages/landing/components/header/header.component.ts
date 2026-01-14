import { Component, OnInit, computed  } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router'; 
import { LoginService } from '../../../service/authintication/login.service';
import { LayoutService } from '../../../../layout/service/layout.service';


@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})




export class HeaderComponent implements OnInit {
  username: string | null = null;
  isLoggedIn: boolean = false;
  showDropdown: boolean = false;

  // نقرأ حالة الدارك مود مباشرة من السيرفس باستخدام computed signal
  isDarkMode = computed(() => this.layoutService.layoutConfig().darkTheme);

  constructor(
    private loginService: LoginService,
    private router: Router,
    private layoutService: LayoutService // حقن السيرفس الرسمي هنا
  ) {}

  ngOnInit(): void {
    this.checkLoginStatus();
  }

  // دالة بسيطة ومباشرة لتغيير الثيم
  toggleTheme(): void {
    const config = this.layoutService.layoutConfig();
    this.layoutService.layoutConfig.update((prevConfig) => ({
      ...prevConfig,
      darkTheme: !config.darkTheme
    }));
  }

  checkLoginStatus(): void {
    this.isLoggedIn = this.loginService.isLoggedIn();
    if (this.isLoggedIn) {
      const userInfo = sessionStorage.getItem('auth_user');
      if (userInfo) {
        const parsed = JSON.parse(userInfo);
        const user = parsed.user;
        if (user) {
          this.username = `${user.firstName} ${user.lastName}`;
        } else {
          this.username = 'User';
        }
      }
    }
  }

  logout(): void {
    sessionStorage.clear();
    this.isLoggedIn = false;
    this.username = null;
    this.router.navigate(['']);
  }
  goToProfile(): void {
    const userInfo = sessionStorage.getItem('auth_user');
    if (!userInfo) return;

    const { role } = JSON.parse(userInfo);
    this.router.navigate([role?.toLowerCase() === 'admin' ? '/admin' : '/user']);
  }
}