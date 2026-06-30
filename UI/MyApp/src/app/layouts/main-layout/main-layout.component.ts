import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from 'src/app/core/services/auth.service';

@Component({
    selector: 'app-main-layout',
    templateUrl: './main-layout.component.html',
    styleUrls: ['./main-layout.component.css']
})
export class MainLayoutComponent implements OnInit {
    menuItems = [
        {
            title: 'Dashboard',
            icon: 'bi bi-speedometer2',
            route: '/dashboard',
            roles: ['TenantAdmin', 'SuperAdmin','Developer']
        },
        {
            title: 'Applications',
            icon: 'bi bi-grid',
            route: '/applications',
            roles: ['TenantAdmin', 'SuperAdmin']
        },
        {
            title: 'Users',
            icon: 'bi bi-people',
            route: '/users',
            roles: ['TenantAdmin', 'SuperAdmin']
        },
        {
            title: 'Tenants',
            icon: 'bi bi-buildings',
            route: '/tenants',
            roles: ['SuperAdmin']
        },
        {

            title: 'Providers',
            icon: 'bi bi-hdd-network',
            route: '/providers',
            roles: ['TenantAdmin', 'SuperAdmin']

        },
        {       
        title: 'Messages',
        icon: 'bi bi-envelope',
        route: '/messages',
        roles: ['TenantAdmin', 'SuperAdmin']
        },
                {       
        title: 'Contacts',
        icon: 'bi bi-people me-2',
        route: '/contacts',
        roles: ['TenantAdmin', 'SuperAdmin']
        },
                        {       
        title: 'Templates',
        icon: 'bi bi-file-earmark-text me-2',
        route: '/templates',
        roles: ['TenantAdmin', 'SuperAdmin']
        },
                        {       
        title: 'Campaigns',
        icon: 'bi bi-megaphone',
        route: '/campaigns',
        roles: ['TenantAdmin', 'SuperAdmin']
        },
                             {       
        title: 'Contact Lists',
        icon: 'bi bi-collection me-2',
        route: '/contact-lists',
        roles: ['TenantAdmin', 'SuperAdmin']
        }
    ];
    visibleMenuItems!: { title: string; route: string; roles: string[], icon: string; }[];

    constructor(
        public authService: AuthService,
        private router: Router
    ) { }
    ngOnInit(): void {
        this.visibleMenuItems =
            this.menuItems.filter(item =>
                item.roles.some(role =>
                    this.authService.hasRole(role)
                )
            );
    }


    logout(): void {

        this.authService.logout();

        this.router.navigate([
            '/login'
        ]);
    }
    hasAnyRole(roles: string[]): boolean {
        return roles.some(role =>
            this.authService.hasRole(role)
        );
    }

}
