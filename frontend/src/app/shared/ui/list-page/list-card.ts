import { Directive, inject, TemplateRef } from '@angular/core';

/** The content of a phone card of `app-list-page`; the row actions stay beside it. */
@Directive({ selector: 'ng-template[appListCard]' })
export class ListCard {
  readonly template = inject<TemplateRef<unknown>>(TemplateRef);
}
