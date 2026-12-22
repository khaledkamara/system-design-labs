<?php

declare(strict_types=1);

namespace ClinicHub\Settings;

use Attritect\Attributes\CrudPage;
use Attritect\Attributes\Field;
use Attritect\Attributes\Grid;
use Attritect\Attributes\Required;
use Attritect\Attributes\SafeText;
use Attritect\Attributes\Search;
use Attritect\Attributes\Unique;

// A Declared Page (Book Chapter 3), run by Attritect for PHP. The engine stamps and filters chainId.
#[CrudPage('clinics', title: 'Clinics', itemTitle: 'Clinic', defaultSort: 'name', lookupText: 'name', permission: 'clinics')]
class ClinicModel
{
    public int $id = 0;

    #[Grid(sortable: true), Field, Search('contains'), Required, SafeText(100), Unique]
    public string $name = '';
}
